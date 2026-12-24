#!/bin/bash

# Set AWS environment variables
export AWS_ENDPOINT_URL="http://localhost:4566"
export AWS_REGION="us-east-1"
export AWS_ACCESS_KEY_ID="dummy"
export AWS_SECRET_ACCESS_KEY="dummy"
export AWS_CLI_READ_TIMEOUT=30

# Wait for LocalStack health
echo "Waiting for LocalStack health at http://localhost:4566/_localstack/... (retries up to 30s)"
for i in {1..5}; do
    if curl -f -m 10 http://localhost:4566/_localstack/ > /dev/null; then
        echo "LocalStack health check passed."
        break
    else
        echo "Attempt $i failed, retrying in 10 seconds..."
        sleep 10
    fi
done

# Create S3 bucket
echo "Creating S3 bucket studentcrm-frontend..."
aws --endpoint-url $AWS_ENDPOINT_URL s3 mb s3://studentcrm-frontend

# Enable website hosting if supported
echo "Checking if website hosting is supported for the bucket..."
if aws s3api put-bucket-website --bucket studentcrm-frontend --website-configuration 'FileBrowser: {"IndexDocument": "index.html", "ErrorDocument": "error.html"}' --endpoint-url $AWS_ENDPOINT_URL > /dev/null 2>&1; then
    echo "Website hosting enabled successfully."
else
    echo "Website hosting not supported or failed. Skipping."
fi

# Create DynamoDB table if available
if aws dynamodb create-table \n    --table-name StudentCrmUsers \n    --region $AWS_REGION \n    --endpoint-url $AWS_ENDPOINT_URL \n    --attribute-definitions AttributeName=userId,AttributeType=S \n    --key-schema AttributeName=userId,KeyType=HASH \n    --provisioned-throughput ReadCapacityUnits=5,WriteCapacityUnits=5 \n    --table-class PAY_PER_REQUEST > /dev/null 2>&1; then
    echo "DynamoDB table StudentCrmUsers created successfully."
else
    echo "DynamoDB create-table not available or failed. Skipping."
fi

# Print summary
echo "\n✅ Bootstrap completed:"
echo "- S3 bucket studentcrm-frontend created"
echo "- DynamoDB table StudentCrmUsers created (if supported)"

# Make script executable
chmod +x "$0"