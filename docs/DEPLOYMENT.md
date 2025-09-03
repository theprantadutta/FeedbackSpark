# Build and Deployment Guide

This guide covers building and deploying FeedbackSpark to various environments and platforms.

## 📋 Table of Contents

- [Build Process](#build-process)
- [Production Builds](#production-builds)
- [Docker Deployment](#docker-deployment)
- [Cloud Deployment](#cloud-deployment)
- [Traditional Server Deployment](#traditional-server-deployment)
- [Environment Configuration](#environment-configuration)
- [CI/CD Pipeline](#cicd-pipeline)
- [Monitoring and Maintenance](#monitoring-and-maintenance)

## 🔨 Build Process

### Backend Build (.NET 8)

#### Development Build
```bash
cd backend

# Restore dependencies
dotnet restore

# Build solution
dotnet build

# Run tests
dotnet test

# Build specific project
dotnet build FeedbackSpark.API/FeedbackSpark.API.csproj
```

#### Release Build
```bash
cd backend

# Build in Release configuration
dotnet build --configuration Release

# Publish self-contained application
dotnet publish FeedbackSpark.API/FeedbackSpark.API.csproj \
  --configuration Release \
  --output ./publish \
  --self-contained true \
  --runtime linux-x64

# Publish framework-dependent application
dotnet publish FeedbackSpark.API/FeedbackSpark.API.csproj \
  --configuration Release \
  --output ./publish \
  --self-contained false
```

### Frontend Build (Next.js 14)

#### Development Build
```bash
cd frontend

# Install dependencies
npm install

# Build for development
npm run build

# Start development server
npm run dev
```

#### Production Build
```bash
cd frontend

# Install production dependencies only
npm ci --only=production

# Build for production
npm run build

# Start production server
npm start

# Alternative: Export static files
npm run build
npm run export
```

#### Build Optimization
```bash
# Analyze bundle size
npm install --save-dev @next/bundle-analyzer

# Add to next.config.js
const withBundleAnalyzer = require('@next/bundle-analyzer')({
  enabled: process.env.ANALYZE === 'true',
})

# Run analysis
ANALYZE=true npm run build
```

## 🏭 Production Builds

### Backend Production Configuration

#### 1. Update appsettings.Production.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "FeedbackSpark": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=prod-db-server;Database=feedbackspark;Username=app_user;Password=secure_password;SSL Mode=Require;"
  },
  "JWT": {
    "Secret": "your-production-jwt-secret-minimum-32-characters-long",
    "Issuer": "FeedbackSpark",
    "Audience": "FeedbackSpark-Users",
    "ExpiryMinutes": 60
  },
  "AllowedHosts": "yourdomain.com,www.yourdomain.com,api.yourdomain.com",
  "Cors": {
    "AllowedOrigins": ["https://yourdomain.com", "https://www.yourdomain.com"]
  }
}
```

#### 2. Production Build Script
```bash
#!/bin/bash
# build-backend.sh

echo "Building FeedbackSpark Backend for Production..."

cd backend

# Clean previous builds
dotnet clean --configuration Release

# Restore packages
dotnet restore

# Run tests
dotnet test --configuration Release --no-restore

# Build application
dotnet build --configuration Release --no-restore

# Publish application
dotnet publish FeedbackSpark.API/FeedbackSpark.API.csproj \
  --configuration Release \
  --output ./publish \
  --no-restore \
  --self-contained false

echo "Backend build completed successfully!"
echo "Published files are in: backend/publish/"
```

### Frontend Production Configuration

#### 1. Update next.config.js for Production
```javascript
/** @type {import('next').NextConfig} */
const nextConfig = {
  output: 'standalone',
  compress: true,
  poweredByHeader: false,
  generateEtags: false,
  env: {
    NEXT_PUBLIC_API_URL: process.env.NEXT_PUBLIC_API_URL,
  },
  async headers() {
    return [
      {
        source: '/(.*)',
        headers: [
          {
            key: 'X-Frame-Options',
            value: 'DENY',
          },
          {
            key: 'X-Content-Type-Options',
            value: 'nosniff',
          },
          {
            key: 'Referrer-Policy',
            value: 'strict-origin-when-cross-origin',
          },
        ],
      },
    ]
  },
}

module.exports = nextConfig
```

#### 2. Production Build Script
```bash
#!/bin/bash
# build-frontend.sh

echo "Building FeedbackSpark Frontend for Production..."

cd frontend

# Install dependencies
npm ci

# Run linting
npm run lint

# Build application
npm run build

echo "Frontend build completed successfully!"
echo "Built files are in: frontend/.next/"
```

## 🐳 Docker Deployment

### Production Docker Setup

#### 1. Multi-stage Backend Dockerfile
```dockerfile
# backend/Dockerfile.prod
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["FeedbackSpark.API/FeedbackSpark.API.csproj", "FeedbackSpark.API/"]
COPY ["FeedbackSpark.Core/FeedbackSpark.Core.csproj", "FeedbackSpark.Core/"]
COPY ["FeedbackSpark.Data/FeedbackSpark.Data.csproj", "FeedbackSpark.Data/"]
RUN dotnet restore "FeedbackSpark.API/FeedbackSpark.API.csproj"

COPY . .
WORKDIR "/src/FeedbackSpark.API"
RUN dotnet build "FeedbackSpark.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FeedbackSpark.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser
USER appuser

ENTRYPOINT ["dotnet", "FeedbackSpark.API.dll"]
```

#### 2. Production Frontend Dockerfile
```dockerfile
# frontend/Dockerfile.prod
FROM node:20-alpine AS base
RUN apk add --no-cache libc6-compat
WORKDIR /app

FROM base AS deps
COPY package.json package-lock.json* ./
RUN npm ci

FROM base AS builder
WORKDIR /app
COPY --from=deps /app/node_modules ./node_modules
COPY . .
RUN npm run build

FROM base AS runner
WORKDIR /app

ENV NODE_ENV production
ENV NEXT_TELEMETRY_DISABLED 1

RUN addgroup --system --gid 1001 nodejs
RUN adduser --system --uid 1001 nextjs

COPY --from=builder /app/public ./public
COPY --from=builder --chown=nextjs:nodejs /app/.next/standalone ./
COPY --from=builder --chown=nextjs:nodejs /app/.next/static ./.next/static

USER nextjs

EXPOSE 3000
ENV PORT 3000
ENV HOSTNAME "0.0.0.0"

CMD ["node", "server.js"]
```

#### 3. Production Docker Compose
```yaml
# docker-compose.prod.yml
version: '3.8'

services:
  postgres:
    image: postgres:15-alpine
    environment:
      POSTGRES_DB: feedbackspark
      POSTGRES_USER: ${DB_USER}
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./backup:/backup
    restart: unless-stopped
    networks:
      - app-network

  backend:
    build:
      context: ./backend
      dockerfile: Dockerfile.prod
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Host=postgres;Database=feedbackspark;Username=${DB_USER};Password=${DB_PASSWORD}
    depends_on:
      - postgres
    restart: unless-stopped
    networks:
      - app-network

  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile.prod
    environment:
      - NEXT_PUBLIC_API_URL=https://api.yourdomain.com
    depends_on:
      - backend
    restart: unless-stopped
    networks:
      - app-network

  nginx:
    image: nginx:alpine
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf
      - ./nginx/ssl:/etc/nginx/ssl
    depends_on:
      - frontend
      - backend
    restart: unless-stopped
    networks:
      - app-network

volumes:
  postgres_data:

networks:
  app-network:
    driver: bridge
```

#### 4. Nginx Configuration
```nginx
# nginx/nginx.conf
events {
    worker_connections 1024;
}

http {
    upstream backend {
        server backend:80;
    }

    upstream frontend {
        server frontend:3000;
    }

    server {
        listen 80;
        server_name yourdomain.com www.yourdomain.com;
        return 301 https://$server_name$request_uri;
    }

    server {
        listen 443 ssl http2;
        server_name yourdomain.com www.yourdomain.com;

        ssl_certificate /etc/nginx/ssl/cert.pem;
        ssl_certificate_key /etc/nginx/ssl/key.pem;

        # Frontend
        location / {
            proxy_pass http://frontend;
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
        }

        # Backend API
        location /api/ {
            proxy_pass http://backend;
            proxy_set_header Host $host;
            proxy_set_header X-Real-IP $remote_addr;
            proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
            proxy_set_header X-Forwarded-Proto $scheme;
        }

        # Swagger (disable in production)
        location /swagger {
            return 404;
        }
    }
}
```

### Docker Deployment Commands

```bash
# Build and deploy production
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up --build -d

# View logs
docker-compose logs -f

# Scale services
docker-compose up --scale backend=2 --scale frontend=2

# Update specific service
docker-compose build backend
docker-compose up -d backend

# Backup database
docker-compose exec postgres pg_dump -U postgres feedbackspark > backup.sql

# Restore database
docker-compose exec -T postgres psql -U postgres feedbackspark < backup.sql
```

## ☁️ Cloud Deployment

### AWS Deployment

#### 1. Using AWS ECS with Fargate
```bash
# Install AWS CLI
aws configure

# Create ECR repositories
aws ecr create-repository --repository-name feedbackspark-backend
aws ecr create-repository --repository-name feedbackspark-frontend

# Build and push images
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin 123456789012.dkr.ecr.us-east-1.amazonaws.com

docker build -t feedbackspark-backend ./backend
docker tag feedbackspark-backend:latest 123456789012.dkr.ecr.us-east-1.amazonaws.com/feedbackspark-backend:latest
docker push 123456789012.dkr.ecr.us-east-1.amazonaws.com/feedbackspark-backend:latest

docker build -t feedbackspark-frontend ./frontend
docker tag feedbackspark-frontend:latest 123456789012.dkr.ecr.us-east-1.amazonaws.com/feedbackspark-frontend:latest
docker push 123456789012.dkr.ecr.us-east-1.amazonaws.com/feedbackspark-frontend:latest
```

#### 2. Using AWS App Runner
```yaml
# apprunner.yaml
version: 1.0
runtime: docker
build:
  commands:
    build:
      - echo Build started on `date`
      - docker build -t feedbackspark .
run:
  runtime-version: latest
  command: dotnet FeedbackSpark.API.dll
  network:
    port: 80
    env: PORT
  env:
    - name: ASPNETCORE_ENVIRONMENT
      value: Production
```

### Azure Deployment

#### 1. Using Azure Container Instances
```bash
# Create resource group
az group create --name feedbackspark-rg --location eastus

# Create container registry
az acr create --resource-group feedbackspark-rg --name feedbacksparkacr --sku Basic

# Build and push images
az acr build --registry feedbacksparkacr --image feedbackspark-backend ./backend
az acr build --registry feedbacksparkacr --image feedbackspark-frontend ./frontend

# Deploy container group
az container create \
  --resource-group feedbackspark-rg \
  --name feedbackspark-app \
  --image feedbacksparkacr.azurecr.io/feedbackspark-backend:latest \
  --dns-name-label feedbackspark-api \
  --ports 80
```

#### 2. Using Azure App Service
```bash
# Create App Service plan
az appservice plan create --name feedbackspark-plan --resource-group feedbackspark-rg --sku B1 --is-linux

# Create web app
az webapp create --resource-group feedbackspark-rg --plan feedbackspark-plan --name feedbackspark-api --deployment-container-image-name feedbacksparkacr.azurecr.io/feedbackspark-backend:latest
```

### Google Cloud Platform

#### 1. Using Cloud Run
```bash
# Build and push to Container Registry
gcloud builds submit --tag gcr.io/PROJECT-ID/feedbackspark-backend ./backend
gcloud builds submit --tag gcr.io/PROJECT-ID/feedbackspark-frontend ./frontend

# Deploy to Cloud Run
gcloud run deploy feedbackspark-backend \
  --image gcr.io/PROJECT-ID/feedbackspark-backend \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated

gcloud run deploy feedbackspark-frontend \
  --image gcr.io/PROJECT-ID/feedbackspark-frontend \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated
```

## 🖥️ Traditional Server Deployment

### Linux Server (Ubuntu/Debian)

#### 1. Install Prerequisites
```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install .NET 8
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt update
sudo apt install -y dotnet-sdk-8.0

# Install Node.js 20
curl -fsSL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt install -y nodejs

# Install PostgreSQL
sudo apt install -y postgresql postgresql-contrib

# Install Nginx
sudo apt install -y nginx

# Install PM2 for Node.js process management
sudo npm install -g pm2
```

#### 2. Deploy Backend
```bash
# Create application user
sudo useradd -m -s /bin/bash feedbackspark
sudo usermod -aG sudo feedbackspark

# Copy application files
sudo cp -r backend/publish /opt/feedbackspark-api
sudo chown -R feedbackspark:feedbackspark /opt/feedbackspark-api

# Create systemd service
sudo tee /etc/systemd/system/feedbackspark-api.service > /dev/null <<EOF
[Unit]
Description=FeedbackSpark API
After=network.target

[Service]
Type=notify
User=feedbackspark
WorkingDirectory=/opt/feedbackspark-api
ExecStart=/usr/bin/dotnet FeedbackSpark.API.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=feedbackspark-api
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
EOF

# Enable and start service
sudo systemctl enable feedbackspark-api
sudo systemctl start feedbackspark-api
sudo systemctl status feedbackspark-api
```

#### 3. Deploy Frontend
```bash
# Copy frontend files
sudo cp -r frontend/.next /opt/feedbackspark-frontend
sudo cp frontend/package.json /opt/feedbackspark-frontend/
sudo chown -R feedbackspark:feedbackspark /opt/feedbackspark-frontend

# Install production dependencies
cd /opt/feedbackspark-frontend
sudo -u feedbackspark npm ci --only=production

# Create PM2 ecosystem file
sudo -u feedbackspark tee /opt/feedbackspark-frontend/ecosystem.config.js > /dev/null <<EOF
module.exports = {
  apps: [{
    name: 'feedbackspark-frontend',
    script: 'server.js',
    cwd: '/opt/feedbackspark-frontend',
    instances: 'max',
    exec_mode: 'cluster',
    env: {
      NODE_ENV: 'production',
      PORT: 3000
    }
  }]
}
EOF

# Start with PM2
sudo -u feedbackspark pm2 start ecosystem.config.js
sudo -u feedbackspark pm2 save
sudo -u feedbackspark pm2 startup
```

#### 4. Configure Nginx
```bash
# Create Nginx configuration
sudo tee /etc/nginx/sites-available/feedbackspark > /dev/null <<EOF
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com;

    location / {
        proxy_pass http://localhost:3000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
        proxy_cache_bypass \$http_upgrade;
    }

    location /api/ {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
}
EOF

# Enable site
sudo ln -s /etc/nginx/sites-available/feedbackspark /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl reload nginx
```

#### 5. SSL with Let's Encrypt
```bash
# Install Certbot
sudo apt install -y certbot python3-certbot-nginx

# Obtain SSL certificate
sudo certbot --nginx -d yourdomain.com -d www.yourdomain.com

# Auto-renewal
sudo crontab -e
# Add: 0 12 * * * /usr/bin/certbot renew --quiet
```

## 🔧 Environment Configuration

### Production Environment Variables

#### Backend (.env.production)
```env
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Host=prod-db;Database=feedbackspark;Username=app_user;Password=secure_password
JWT__Secret=your-production-jwt-secret-minimum-32-characters-long
JWT__Issuer=FeedbackSpark
JWT__Audience=FeedbackSpark-Users
JWT__ExpiryMinutes=60
AllowedHosts=yourdomain.com,www.yourdomain.com,api.yourdomain.com
Cors__AllowedOrigins__0=https://yourdomain.com
Cors__AllowedOrigins__1=https://www.yourdomain.com
```

#### Frontend (.env.production)
```env
NODE_ENV=production
NEXT_PUBLIC_API_URL=https://api.yourdomain.com
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_live_your_stripe_key
NEXT_TELEMETRY_DISABLED=1
```

## 🚀 CI/CD Pipeline

### GitHub Actions Workflow

Create `.github/workflows/deploy.yml`:

```yaml
name: Deploy to Production

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 8.0.x
          
      - name: Setup Node.js
        uses: actions/setup-node@v4
        with:
          node-version: 20
          
      - name: Restore backend dependencies
        run: dotnet restore backend/
        
      - name: Build backend
        run: dotnet build backend/ --no-restore
        
      - name: Test backend
        run: dotnet test backend/ --no-build --verbosity normal
        
      - name: Install frontend dependencies
        run: npm ci
        working-directory: frontend/
        
      - name: Build frontend
        run: npm run build
        working-directory: frontend/
        
      - name: Test frontend
        run: npm test
        working-directory: frontend/

  deploy:
    needs: test
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    
    steps:
      - uses: actions/checkout@v4
      
      - name: Deploy to production
        run: |
          # Add your deployment commands here
          echo "Deploying to production..."
```

## 📊 Monitoring and Maintenance

### Health Checks
```bash
# Backend health
curl https://api.yourdomain.com/health

# Frontend health
curl https://yourdomain.com

# Database health
docker-compose exec postgres pg_isready
```

### Log Monitoring
```bash
# Backend logs
sudo journalctl -u feedbackspark-api -f

# Frontend logs
sudo -u feedbackspark pm2 logs feedbackspark-frontend

# Nginx logs
sudo tail -f /var/log/nginx/access.log
sudo tail -f /var/log/nginx/error.log
```

### Backup Strategy
```bash
# Database backup script
#!/bin/bash
BACKUP_DIR="/backup/feedbackspark"
DATE=$(date +%Y%m%d_%H%M%S)

mkdir -p $BACKUP_DIR

# Backup database
docker-compose exec -T postgres pg_dump -U postgres feedbackspark > $BACKUP_DIR/db_backup_$DATE.sql

# Backup application files
tar -czf $BACKUP_DIR/app_backup_$DATE.tar.gz /opt/feedbackspark-api /opt/feedbackspark-frontend

# Keep only last 7 days of backups
find $BACKUP_DIR -name "*.sql" -mtime +7 -delete
find $BACKUP_DIR -name "*.tar.gz" -mtime +7 -delete
```

### Update Strategy
```bash
# Zero-downtime deployment script
#!/bin/bash

# Pull latest code
git pull origin main

# Build new version
docker-compose build

# Rolling update
docker-compose up -d --no-deps backend
sleep 30
docker-compose up -d --no-deps frontend

# Verify deployment
curl -f https://api.yourdomain.com/health || exit 1
curl -f https://yourdomain.com || exit 1

echo "Deployment completed successfully!"
```

This comprehensive deployment guide covers all major deployment scenarios and provides the foundation for running FeedbackSpark in production environments.
