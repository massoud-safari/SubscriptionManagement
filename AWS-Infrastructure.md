# AWS Infrastructure Setup for Subscription Management

## Overview
This document outlines the AWS infrastructure setup for the Subscription Management system with authentication and authorization using AWS Cognito.

## AWS Services Required

### 1. AWS Cognito User Pool
```bash
# Create User Pool
aws cognito-idp create-user-pool \
    --pool-name "SubscriptionManagement" \
    --policies "PasswordPolicy={MinimumLength=8,RequireUppercase=true,RequireLowercase=true,RequireNumbers=true,RequireSymbols=true}" \
    --auto-verified-attributes email \
    --username-attributes email
```

### 2. AWS Cognito User Pool Client
```bash
# Create User Pool Client
aws cognito-idp create-user-pool-client \
    --user-pool-id <USER_POOL_ID> \
    --client-name "SubscriptionManagementClient" \
    --generate-secret \
    --supported-identity-providers COGNITO \
    --callback-urls "https://localhost:5001/signin-oidc" \
    --logout-urls "https://localhost:5001/signout-oidc" \
    --allowed-o-auth-flows code \
    --allowed-o-auth-scopes openid email profile \
    --allowed-o-auth-flows-user-pool-client
```

### 3. RDS Database (Production)
```bash
# Create RDS SQL Server instance
aws rds create-db-instance \
    --db-instance-identifier subscription-management-db \
    --db-instance-class db.t3.micro \
    --engine sqlserver-ex \
    --master-username admin \
    --master-user-password <SECURE_PASSWORD> \
    --allocated-storage 20 \
    --vpc-security-group-ids <SECURITY_GROUP_ID> \
    --db-subnet-group-name <SUBNET_GROUP_NAME>
```

### 4. Application Load Balancer
```bash
# Create Application Load Balancer
aws elbv2 create-load-balancer \
    --name subscription-management-alb \
    --subnets <SUBNET_ID_1> <SUBNET_ID_2> \
    --security-groups <SECURITY_GROUP_ID>
```

### 5. ECS Fargate Service
```bash
# Create ECS Cluster
aws ecs create-cluster --cluster-name subscription-management

# Create Task Definition (see task-definition.json)
aws ecs register-task-definition --cli-input-json file://task-definition.json

# Create Service
aws ecs create-service \
    --cluster subscription-management \
    --service-name subscription-api \
    --task-definition subscription-management-api:1 \
    --desired-count 2 \
    --launch-type FARGATE \
    --network-configuration "awsvpcConfiguration={subnets=[<SUBNET_IDS>],securityGroups=[<SECURITY_GROUP_ID>],assignPublicIp=ENABLED}"
```

## Configuration Files

### appsettings.Production.json (API)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<RDS_ENDPOINT>;Database=SubscriptionManagementDb;User Id=admin;Password=<PASSWORD>;TrustServerCertificate=true;"
  },
  "AWS": {
    "Region": "us-east-1",
    "UserPoolId": "<USER_POOL_ID>",
    "UserPoolClientId": "<CLIENT_ID>"
  },
  "Jwt": {
    "Authority": "https://cognito-idp.us-east-1.amazonaws.com/<USER_POOL_ID>",
    "Audience": "<CLIENT_ID>"
  }
}
```

### appsettings.Production.json (Blazor)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<RDS_ENDPOINT>;Database=SubscriptionManagementDb;User Id=admin;Password=<PASSWORD>;TrustServerCertificate=true;"
  },
  "AWS": {
    "Region": "us-east-1",
    "UserPoolId": "<USER_POOL_ID>",
    "UserPoolClientId": "<CLIENT_ID>",
    "UserPoolClientSecret": "<CLIENT_SECRET>"
  },
  "ApiBaseUrl": "https://<ALB_DNS_NAME>/"
}
```

## Security Groups

### API Security Group
- Inbound: Port 80/443 from ALB Security Group
- Outbound: Port 1433 to RDS Security Group

### RDS Security Group
- Inbound: Port 1433 from API Security Group
- Outbound: None

### ALB Security Group
- Inbound: Port 80/443 from 0.0.0.0/0
- Outbound: Port 80/443 to API Security Group

## Environment Variables

### For ECS Task Definition
```json
{
  "environment": [
    {
      "name": "ASPNETCORE_ENVIRONMENT",
      "value": "Production"
    },
    {
      "name": "AWS_DEFAULT_REGION",
      "value": "us-east-1"
    }
  ],
  "secrets": [
    {
      "name": "ConnectionStrings__DefaultConnection",
      "valueFrom": "arn:aws:secretsmanager:us-east-1:ACCOUNT:secret:rds-connection-string"
    }
  ]
}
```

## Deployment Steps

1. **Setup AWS CLI and configure credentials**
2. **Create VPC and networking components**
3. **Create RDS instance**
4. **Create Cognito User Pool and Client**
5. **Build and push Docker images to ECR**
6. **Create ECS cluster and services**
7. **Configure ALB with target groups**
8. **Update DNS records**

## Cost Estimation (Monthly)

- **RDS db.t3.micro**: ~$15
- **ECS Fargate (2 tasks)**: ~$30
- **ALB**: ~$20
- **Cognito**: Free tier (up to 50,000 MAUs)
- **Total**: ~$65/month

## Monitoring and Logging

- **CloudWatch Logs**: Application logs
- **CloudWatch Metrics**: Performance monitoring
- **AWS X-Ray**: Distributed tracing
- **CloudWatch Alarms**: Error rate and latency alerts

## Security Best Practices

1. **Use AWS Secrets Manager** for database credentials
2. **Enable VPC Flow Logs** for network monitoring
3. **Use IAM roles** instead of access keys
4. **Enable CloudTrail** for API auditing
5. **Use HTTPS everywhere** with ACM certificates
6. **Regular security updates** for container images