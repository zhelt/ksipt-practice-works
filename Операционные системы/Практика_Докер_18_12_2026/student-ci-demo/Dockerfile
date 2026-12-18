FROM python:3.11-slim

LABEL maintainer="student@example.com"
LABEL description="Учебное приложение для проверки CI/CD в GitLab"

WORKDIR /app

COPY app.py .

ENV PYTHONUNBUFFERED=1

CMD ["python", "app.py"]
