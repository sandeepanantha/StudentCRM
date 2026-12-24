FROM python:3.12-slim
RUN useradd -m appuser
WORKDIR /app
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt
COPY agent.py alerts.py .
ENV PYTHONUNBUFFERED=1
USER appuser
CMD ["python", "agent.py"]
