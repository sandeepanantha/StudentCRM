# Kubernetes Log Agent for StudentCRM

## Environment Variables

| Variable | Description |
|---------|-------------|
| `LLM_BASE_URL` | Base URL of LLM API (e.g., `https://api.openai.com`) |
| `LLM_API_KEY` | API key for LLM service |
| `LLM_MODEL` | LLM model name (e.g., `gpt-4`) |
| `SMTP_HOST`, `SMTP_PORT`, `SMTP_USER`, `SMTP_PASS` | SMTP settings for email alerts |
| `ALERT_TO_EMAIL` | Email address to send alerts to |
| `SES_ENABLED` | Enable SES (boto3) for email alerts (default: false) |

## Local Run Instructions

1. Create a `.env` file with the required environment variables:

```env
LLM_BASE_URL=https://api.openai.com
LLM_API_KEY=your_llm_api_key
LLM_MODEL=gpt-4
SMTP_HOST=smtp.gmail.com
SMTP_PORT=587
SMTP_USER=security@company.com
SMTP_PASS=your_smtp_password
ALERT_TO_EMAIL=security@company.com
SES_ENABLED=false
```

2. Run the agent:

```bash
python3 -m venv venv && source venv/bin/activate && pip install -r requirements.txt && python agent.py
```

## Kubernetes Deployment

Deploy using a Kubernetes manifest (e.g., `deployment.yaml`):

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: student-crm-log-agent
spec:
  replicas: 1
  selector:
    matchLabels:
      app: log-agent
  template:
    metadata:
      labels:
        app: log-agent
    spec:
      containers:
        - name: log-agent
          image: student-crm-log-agent:v1
          env:
            - name: LLM_BASE_URL
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: llm_base_url
            - name: LLM_API_KEY
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: llm_api_key
            - name: LLM_MODEL
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: llm_model
            - name: SMTP_HOST
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: smtp_host
            - name: SMTP_PORT
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: smtp_port
            - name: SMTP_USER
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: smtp_user
            - name: SMTP_PASS
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: smtp_pass
            - name: ALERT_TO_EMAIL
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: alert_to_email
            - name: SES_ENABLED
              valueFrom:
                configMapKeyRef:
                  name: config
                  key: ses_enabled
```

## Usage

The agent polls Kubernetes pods with label `app=backend` every 30 seconds, reads logs from the last 120 seconds, parses JSON events, applies rule-based filters, and sends alerts via email if anomalies are detected.
