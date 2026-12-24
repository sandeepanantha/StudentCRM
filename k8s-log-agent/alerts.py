import smtplib
from email.mime.text import MIMEText
from email.mime.multipart import MIMEMultipart
import boto3

# Alert configuration
ALERT_TO_EMAIL = "security@company.com"
SMTP_HOST = "smtp.gmail.com"
SMTP_PORT = 587
SMTP_USER = "security@company.com"
SMTP_PASS = "your_smtp_password"
SES_ENABLED = False

# Send alert function
def send_alert(assessment, events):
    """Send alert via email (SMTP or SES)."""
    try:
        if SES_ENABLED:
            # Use SES (boto3)
            client = boto3.client('ses', region_name='us-east-1')
            message = {
                'Subject': {'data': f"Anomaly Detected: {assessment.get('attack_pattern', 'Unknown')}"},
                'Body': {
                    'Html': {'data': f"<h2>Alert: {assessment['attack_pattern']}</h2><p>Source IP: {assessment.get('source_ip')}</p><p>Username: {assessment.get('username')}</p><p>Timestamp: {assessment.get('timestamp')}</p><p>Summary: {assessment.get('summary')}</p><p>Recommended Action: {assessment.get('recommended_action')}</p>"},
                    'Text': {'data': f"Alert: {assessment['attack_pattern']}\nSource IP: {assessment.get('source_ip')}\nUsername: {assessment.get('username')}\nTimestamp: {assessment.get('timestamp')}\nSummary: {assessment.get('summary')}\nRecommended Action: {assessment.get('recommended_action')}"}
                }
            }
            response = client.send_email(
                Source=SMTP_USER,
                Destination=[ALERT_TO_EMAIL],
                Message=message
            )
            print("Alert sent via SES")
        else:
            # Use SMTP
            import smtplib
            from email.mime.text import MIMEText
            from email.mime.multipart import MIMEMultipart
            
            subject = f"Anomaly Detected: {assessment.get('attack_pattern', 'Unknown')}"
            body_html = f"<h2>Alert: {assessment['attack_pattern']}</h2><p>Source IP: {assessment.get('source_ip')}</p><p>Username: {assessment.get('username')}</p><p>Timestamp: {assessment.get('timestamp')}</p><p>Summary: {assessment.get('summary')}</p><p>Recommended Action: {assessment.get('recommended_action')}</p>"
            body_text = f"Alert: {assessment['attack_pattern']}\nSource IP: {assessment.get('source_ip')}\nUsername: {assessment.get('username')}\nTimestamp: {assessment.get('timestamp')}\nSummary: {assessment.get('summary')}\nRecommended Action: {assessment.get('recommended_action')}"
            
            msg = MIMEMultipart('alternative')
            msg['Subject'] = subject
            msg['From'] = "security@company.com"
            msg['To'] = ALERT_TO_EMAIL
            
            msg.attach(MIMEText(body_html, 'html'))
            msg.attach(MIMEText(body_text, 'plain'))
            
            try:
                server = smtplib.SMTP(SMTP_HOST, SMTP_PORT)
                server.starttls()
                server.login(SMTP_USER, SMTP_PASS)
                server.sendmail(SMTP_USER, [ALERT_TO_EMAIL], msg.as_string())
                server.quit()
                print("Alert sent via SMTP")
            except Exception as e:
                print(f"Failed to send alert via SMTP: {e}")
    except ImportError:
        print("boto3 not available, falling back to SMTP")
        # Fallback to SMTP
        # (implementation above)
