import json
import logging
import time
from datetime import datetime, timedelta
from kubernetes import client, config

# Configuration
POLL_INTERVAL_SECONDS = 30
COOLDOWN_SECONDS = 300
LLM_BASE_URL = "https://api.openai.com"
LLM_API_KEY = "your_llm_api_key"
LLM_MODEL = "gpt-4"

# Setup logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

# In-memory history and cooldown set
history = []
cooldown_set = set()

# Rule-based pre-filter function
def detect_rules(events):
    """Detect potential anomalies based on event patterns."""
    candidates = []
    events_by_ip = {}
    events_by_user = {}
    events_by_source = {}
    failure_events = []
    success_events = []
    ip_to_username = {}
    last_success = {}

    for event in events:
        if event.get("service") != "backend":
            continue
        event_type = event.get("event")
        source_ip = event.get("source_ip")
        username = event.get("username")
        timestamp = event.get("timestamp")
        if not timestamp:
            continue
        dt = datetime.fromisoformat(timestamp.replace('Z', '+00:00'))
        # Convert to UTC for comparison
        utc_dt = dt.astimezone()
        
        if event_type in ["auth.login.success", "auth.login.failure"]:
            if event_type == "auth.login.failure":
                failure_events.append((source_ip, username, utc_dt))
                if source_ip not in events_by_ip:
                    events_by_ip[source_ip] = []
                events_by_ip[source_ip].append((source_ip, username, utc_dt))
                if username not in events_by_user:
                    events_by_user[username] = []
                events_by_user[username].append((source_ip, username, utc_dt))
                if source_ip not in events_by_source:
                    events_by_source[source_ip] = []
                events_by_source[source_ip].append((source_ip, username, utc_dt))
            else:  # success
                success_events.append((source_ip, username, utc_dt))
                if source_ip not in events_by_ip:
                    events_by_ip[source_ip] = []
                events_by_ip[source_ip].append((source_ip, username, utc_dt))
                if username not in events_by_user:
                    events_by_user[username] = []
                events_by_user[username].append((source_ip, username, utc_dt))
                if source_ip not in events_by_source:
                    events_by_source[source_ip] = []
                events_by_source[source_ip].append((source_ip, username, utc_dt))

    # Brute force: >=5 failures from same IP in 5 minutes
    for ip, events in events_by_ip.items():
        failures_in_5min = [e for e in events if e[2] > utc_dt - timedelta(minutes=5) and e[1] == 'auth.login.failure']
        if len(failures_in_5min) >= 5:
            candidates.append({
                "attack_pattern": "brute_force",
                "source_ip": ip,
                "username": None,
                "timestamp": str(utc_dt)
            })

    # Password spraying: >=5 failures from same user across different IPs
    for username, events in events_by_user.items():
        distinct_ips = len(set(e[0] for e in events if e[2] > utc_dt - timedelta(minutes=5) and e[1] == 'auth.login.failure'))
        if distinct_ips >= 3 and len([e for e in events if e[1] == 'auth.login.failure']) >= 5:
            candidates.append({
                "attack_pattern": "password_spraying",
                "source_ip": None,
                "username": username,
                "timestamp": str(utc_dt)
            })

    # Brute force success: failure followed by success within 60s, >=3 failures before
    for ip in events_by_ip:
        recent_failures = [e for e in events_by_ip[ip] if e[2] > utc_dt - timedelta(minutes=5) and e[1] == 'auth.login.failure']
        if len(recent_failures) >= 3:
            success_after_failure = [e for e in success_events if e[0] == ip and e[2] > recent_failures[-1][2] + timedelta(seconds=60)]
            if success_after_failure:
                candidates.append({
                    "attack_pattern": "brute_force_success",
                    "source_ip": ip,
                    "username": None,
                    "timestamp": str(utc_dt)
                })

    # Unusual hours: success at hour <6 or >22 UTC with no prior success that day
    for ip, events in events_by_ip.items():
        for event in events:
            if event[1] == 'auth.login.success':
                dt = event[2]
                hour = dt.hour
                if hour < 6 or hour > 22:
                    if username not in last_success:
                        candidates.append({
                            "attack_pattern": "unusual_hours",
                            "source_ip": ip,
                            "username": username,
                            "timestamp": str(utc_dt)
                        })

    # IP/UA shift: success with different source_ip/user_agent from last success for same user
    for event in success_events:
        ip = event[0]
        username = event[1]
        if username in last_success and last_success[username] != event:
            candidates.append({
                "attack_pattern": "ip_ua_shift",
                "source_ip": ip,
                "username": username,
                "timestamp": str(utc_dt)
            })

    return candidates

# LLM triage function
def llm_triage(candidates):
    """Send request to LLM for final triage."""
    import requests
    headers = {
        'Authorization': f'Bearer {LLM_API_KEY}',
        'Content-Type': 'application/json'
    }
    payload = {
        'model': LLM_MODEL,
        'messages': [
            {'role': 'system', 'content': 'You are a security analyst. Classify the following event as an anomaly. Return only JSON with is_anomaly, severity, attack_pattern, summary, recommended_action.'},
            {'role': 'user', 'content': f'Events: {candidates}'}
        ]
    }
    try:
        response = requests.post(LLM_BASE_URL + '/chat/completions', headers=headers, json=payload)
        if response.status_code == 200:
            result = response.json()
            if result.get('choices'):
                content = result['choices'][0]['message']['content']
                # Defensive parsing
                try:
                    parsed = json.loads(content)
                    return parsed
                except Exception as e:
                    logger.warning(f"Failed to parse LLM response: {e}")
                    return {'is_anomaly': False}
            else:
                return {'is_anomaly': False}
        else:
            logger.error(f"LLM request failed with status {response.status_code}")
            return {'is_anomaly': False}
    except Exception as e:
        logger.error(f"Error calling LLM: {e}")
        return {'is_anomaly': False}

# Alert function
def send_alert(assessment, events):
    """Send alert via email."""
    import smtplib
    from email.mime.text import MIMEText
    from email.mime.multipart import MIMEMultipart
    
    # Build message
    subject = f"Anomaly Detected: {assessment.get('attack_pattern', 'Unknown')}"
    body_html = f"<h2>Alert: {assessment['attack_pattern']}</h2><p>Source IP: {assessment.get('source_ip')}</p><p>Username: {assessment.get('username')}</p><p>Timestamp: {assessment.get('timestamp')}</p><p>Summary: {assessment.get('summary')}</p><p>Recommended Action: {assessment.get('recommended_action')}</p>"
    body_text = f"Alert: {assessment['attack_pattern']}\nSource IP: {assessment.get('source_ip')}\nUsername: {assessment.get('username')}\nTimestamp: {assessment.get('timestamp')}\nSummary: {assessment.get('summary')}\nRecommended Action: {assessment.get('recommended_action')}"
    
    msg = MIMEMultipart('alternative')
    msg['Subject'] = subject
    msg['From'] = "security@company.com"
    msg['To'] = ALERT_TO_EMAIL
    
    msg.attach(MIMEText(body_html, 'html'))
    msg.attach(MIMEText(body_text, 'plain'))
    
    # Send via SMTP
    try:
        server = smtplib.SMTP(SMTP_HOST, SMTP_PORT)
        server.starttls()
        server.login(SMTP_USER, SMTP_PASS)
        server.sendmail(SMTP_USER, [ALERT_TO_EMAIL], msg.as_string())
        server.quit()
        logger.info("Alert sent via SMTP")
    except Exception as e:
        logger.error(f"Failed to send alert via SMTP: {e}")

# Main loop
def main():
    """Main loop to poll logs and detect anomalies."""
    try:
        config.load_incluster_config()
    except Exception:
        config.load_kube_config()
    
    while True:
        try:
            # List pods with label app=backend
            core_v1 = client.CoreV1Api()
            pods = core_v1.list_namespaced_pod(namespace='default', label_selector='app=backend')
            
            events = []
            for pod in pods.items:
                logs = core_v1.read_namespaced_pod_log(name=pod.metadata.name, namespace='default', tail_lines=200, since_seconds=120)
                if logs:
                    lines = logs.split('\n')
                    for line in lines:
                        try:
                            event = json.loads(line)
                            events.append(event)
                        except Exception:
                            continue
            
            # Apply rules and detect candidates
            candidates = detect_rules(events)
            
            # Triage with LLM
            for candidate in candidates:
                if (candidate['source_ip'], candidate['username'], candidate['attack_pattern']) in cooldown_set:
                    continue
                triage = llm_triage([candidate])
                if triage.get('is_anomaly') and triage.get('severity') in ['medium', 'high', 'critical']:
                    send_alert(triage, events)
                
                # Add to cooldown set
                cooldown_set.add((candidate['attack_pattern'], candidate['source_ip'], candidate['username']))
            
            # Cap history
            if len(history) > 5000:
                history.pop(0)
            history.extend(events)
            
        except Exception as e:
            logger.error(f"Error in main loop: {e}")
        time.sleep(POLL_INTERVAL_SECONDS)

if __name__ == "__main__":
    main()