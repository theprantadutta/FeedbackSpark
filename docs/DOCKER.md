# Docker Documentation

Comprehensive guide for running FeedbackSpark with Docker and Docker Compose.

## 📋 Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Docker Images](#docker-images)
- [Docker Compose Setup](#docker-compose-setup)
- [Development with Docker](#development-with-docker)
- [Production with Docker](#production-with-docker)
- [Container Management](#container-management)
- [Networking](#networking)
- [Volumes and Data Persistence](#volumes-and-data-persistence)
- [Environment Variables](#environment-variables)
- [Troubleshooting](#troubleshooting)

## 🎯 Overview

FeedbackSpark uses Docker for:
- **Consistent Development Environment**: Same environment across all machines
- **Easy Deployment**: Single command deployment to any Docker-enabled server
- **Scalability**: Easy horizontal scaling of services
- **Isolation**: Each service runs in its own container
- **Portability**: Run anywhere Docker is supported

### Architecture
```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Frontend      │    │   Backend       │    │   Database      │
│   (Next.js)     │◄──►│   (.NET 8)      │◄──►│   (PostgreSQL)  │
│   Port: 3000    │    │   Port: 5000    │    │   Port: 5432    │
└─────────────────┘    └─────────────────┘    └─────────────────┘
         │                       │                       │
         └───────────────────────┼───────────────────────┘
                                 │
                    ┌─────────────────┐
                    │   Nginx         │
                    │   (Reverse      │
                    │   Proxy)        │
                    │   Port: 80/443  │
                    └─────────────────┘
```

## 📋 Prerequisites

### Required Software
- **Docker**: Version 20.0+ 
  - [Install Docker](https://docs.docker.com/get-docker/)
- **Docker Compose**: Version 2.0+
  - [Install Docker Compose](https://docs.docker.com/compose/install/)

### Verify Installation
```bash
# Check Docker version
docker --version
# Expected: Docker version 20.10.0+

# Check Docker Compose version
docker-compose --version
# Expected: Docker Compose version 2.0.0+

# Test Docker installation
docker run hello-world
```

### System Requirements
- **RAM**: Minimum 4GB, Recommended 8GB
- **Storage**: At least 10GB free space
- **CPU**: 2+ cores recommended
- **OS**: Windows 10+, macOS 10.15+, Linux (any modern distribution)

## 🐳 Docker Images

### Backend Image (FeedbackSpark.API)

#### Development Dockerfile
```dockerfile
# backend/Dockerfile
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
ENTRYPOINT ["dotnet", "FeedbackSpark.API.dll"]
```

#### Build Backend Image
```bash
# Build development image
docker build -t feedbackspark-backend:dev ./backend

# Build production image
docker build -t feedbackspark-backend:prod -f ./backend/Dockerfile.prod ./backend

# Build with specific tag
docker build -t feedbackspark-backend:v1.0.0 ./backend
```

### Frontend Image (Next.js)

#### Development Dockerfile
```dockerfile
# frontend/Dockerfile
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

#### Build Frontend Image
```bash
# Build development image
docker build -t feedbackspark-frontend:dev ./frontend

# Build production image
docker build -t feedbackspark-frontend:prod -f ./frontend/Dockerfile.prod ./frontend
```

### Database Image (PostgreSQL)

We use the official PostgreSQL image with custom initialization:

```dockerfile
# docker/postgres/Dockerfile
FROM postgres:15-alpine

# Copy initialization scripts
COPY init-scripts/ /docker-entrypoint-initdb.d/

# Set default environment variables
ENV POSTGRES_DB=feedbackspark
ENV POSTGRES_USER=postgres
ENV POSTGRES_PASSWORD=password
```

## 🔧 Docker Compose Setup

### Development Configuration

#### docker-compose.yml
```yaml
version: '3.8'

services:
  postgres:
    image: postgres:15-alpine
    container_name: feedbackspark-postgres
    environment:
      POSTGRES_DB: feedbackspark_dev
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: password
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./docker/postgres/init-scripts:/docker-entrypoint-initdb.d
    networks:
      - feedbackspark-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 30s
      timeout: 10s
      retries: 3

  backend:
    build:
      context: ./backend
      dockerfile: Dockerfile
    container_name: feedbackspark-backend
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Host=postgres;Database=feedbackspark_dev;Username=postgres;Password=password
      - JWT__Secret=development-jwt-secret-key-minimum-32-characters
    ports:
      - "5000:80"
    depends_on:
      postgres:
        condition: service_healthy
    volumes:
      - ./backend:/app/src
    networks:
      - feedbackspark-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:80/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile
    container_name: feedbackspark-frontend
    environment:
      - NODE_ENV=development
      - NEXT_PUBLIC_API_URL=http://localhost:5000
    ports:
      - "3000:3000"
    depends_on:
      backend:
        condition: service_healthy
    volumes:
      - ./frontend:/app/src
      - /app/src/node_modules
    networks:
      - feedbackspark-network

volumes:
  postgres_data:

networks:
  feedbackspark-network:
    driver: bridge
```

#### docker-compose.override.yml (Development Overrides)
```yaml
version: '3.8'

services:
  backend:
    volumes:
      - ./backend:/app/src:ro
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ASPNETCORE_URLS=http://+:80
    command: ["dotnet", "watch", "run", "--project", "FeedbackSpark.API"]

  frontend:
    volumes:
      - ./frontend:/app/src:ro
      - /app/src/node_modules
    environment:
      - NODE_ENV=development
      - CHOKIDAR_USEPOLLING=true
    command: ["npm", "run", "dev"]
```

### Production Configuration

#### docker-compose.prod.yml
```yaml
version: '3.8'

services:
  postgres:
    image: postgres:15-alpine
    environment:
      POSTGRES_DB: ${DB_NAME:-feedbackspark}
      POSTGRES_USER: ${DB_USER:-postgres}
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes:
      - postgres_data:/var/lib/postgresql/data
      - ./backup:/backup
    networks:
      - feedbackspark-network
    restart: unless-stopped

  backend:
    build:
      context: ./backend
      dockerfile: Dockerfile.prod
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Host=postgres;Database=${DB_NAME:-feedbackspark};Username=${DB_USER:-postgres};Password=${DB_PASSWORD}
      - JWT__Secret=${JWT_SECRET}
    depends_on:
      - postgres
    networks:
      - feedbackspark-network
    restart: unless-stopped

  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile.prod
    environment:
      - NODE_ENV=production
      - NEXT_PUBLIC_API_URL=${API_URL}
    depends_on:
      - backend
    networks:
      - feedbackspark-network
    restart: unless-stopped

  nginx:
    image: nginx:alpine
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./nginx/ssl:/etc/nginx/ssl:ro
      - ./nginx/logs:/var/log/nginx
    depends_on:
      - frontend
      - backend
    networks:
      - feedbackspark-network
    restart: unless-stopped

volumes:
  postgres_data:

networks:
  feedbackspark-network:
    driver: bridge
```

## 🚀 Development with Docker

### Quick Start
```bash
# Clone repository
git clone [repository-url]
cd FeedbackSpark

# Start development environment
docker-compose up --build

# Or run in detached mode
docker-compose up -d --build
```

### Development Workflow

#### 1. Start Services
```bash
# Start all services
docker-compose up

# Start specific service
docker-compose up postgres
docker-compose up backend
docker-compose up frontend

# Rebuild and start
docker-compose up --build

# Force recreate containers
docker-compose up --force-recreate
```

#### 2. View Logs
```bash
# View all logs
docker-compose logs

# View specific service logs
docker-compose logs backend
docker-compose logs frontend
docker-compose logs postgres

# Follow logs in real-time
docker-compose logs -f backend

# View last 100 lines
docker-compose logs --tail=100 backend
```

#### 3. Execute Commands in Containers
```bash
# Execute command in running container
docker-compose exec backend bash
docker-compose exec frontend sh
docker-compose exec postgres psql -U postgres

# Run one-off commands
docker-compose run backend dotnet ef migrations add InitialCreate
docker-compose run frontend npm install new-package
```

#### 4. Database Operations
```bash
# Access PostgreSQL
docker-compose exec postgres psql -U postgres -d feedbackspark_dev

# Run database migrations
docker-compose exec backend dotnet ef database update

# Create new migration
docker-compose exec backend dotnet ef migrations add MigrationName

# Backup database
docker-compose exec postgres pg_dump -U postgres feedbackspark_dev > backup.sql

# Restore database
docker-compose exec -T postgres psql -U postgres feedbackspark_dev < backup.sql
```

### Hot Reload Development

The development setup includes hot reload for both frontend and backend:

- **Frontend**: Changes to React/Next.js files trigger automatic reload
- **Backend**: Changes to C# files trigger automatic rebuild and restart
- **Database**: Schema changes require manual migration

## 🏭 Production with Docker

### Production Deployment

#### 1. Environment Setup
```bash
# Create production environment file
cp .env.example .env.production

# Edit production variables
nano .env.production
```

#### 2. Deploy to Production
```bash
# Build and start production services
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up --build -d

# Check service status
docker-compose ps

# View production logs
docker-compose logs -f
```

#### 3. SSL Configuration
```bash
# Generate SSL certificates (Let's Encrypt)
docker run --rm -it \
  -v $(pwd)/nginx/ssl:/etc/letsencrypt \
  certbot/certbot certonly \
  --standalone \
  -d yourdomain.com \
  -d www.yourdomain.com

# Update nginx configuration to use SSL
# See nginx/nginx.conf for SSL configuration
```

#### 4. Production Monitoring
```bash
# Monitor resource usage
docker stats

# Check container health
docker-compose ps
docker inspect feedbackspark-backend --format='{{.State.Health.Status}}'

# View system logs
docker-compose logs --since="1h" backend
```

## 🔧 Container Management

### Container Lifecycle

#### Start/Stop Services
```bash
# Start services
docker-compose start

# Stop services
docker-compose stop

# Restart services
docker-compose restart

# Restart specific service
docker-compose restart backend
```

#### Remove Containers
```bash
# Stop and remove containers
docker-compose down

# Remove containers and volumes
docker-compose down -v

# Remove containers, volumes, and images
docker-compose down -v --rmi all

# Remove everything including orphaned containers
docker-compose down -v --remove-orphans
```

#### Scale Services
```bash
# Scale backend to 3 instances
docker-compose up --scale backend=3

# Scale multiple services
docker-compose up --scale backend=2 --scale frontend=2
```

### Image Management

#### Build Images
```bash
# Build all images
docker-compose build

# Build specific service
docker-compose build backend

# Build without cache
docker-compose build --no-cache

# Pull latest base images
docker-compose pull
```

#### Clean Up Images
```bash
# Remove unused images
docker image prune

# Remove all unused images
docker image prune -a

# Remove specific image
docker rmi feedbackspark-backend:dev

# Clean up everything
docker system prune -a --volumes
```

## 🌐 Networking

### Network Configuration

Docker Compose creates an isolated network for FeedbackSpark services:

```yaml
networks:
  feedbackspark-network:
    driver: bridge
    ipam:
      config:
        - subnet: 172.20.0.0/16
```

### Service Communication

Services communicate using service names:
- Frontend → Backend: `http://backend:80`
- Backend → Database: `postgres:5432`
- External → Frontend: `http://localhost:3000`
- External → Backend: `http://localhost:5000`

### Port Mapping

```yaml
services:
  frontend:
    ports:
      - "3000:3000"  # Host:Container
  backend:
    ports:
      - "5000:80"    # Host:Container
  postgres:
    ports:
      - "5432:5432"  # Host:Container
```

### Network Troubleshooting

```bash
# List networks
docker network ls

# Inspect network
docker network inspect feedbackspark_feedbackspark-network

# Test connectivity between containers
docker-compose exec frontend ping backend
docker-compose exec backend ping postgres

# Check port accessibility
docker-compose exec frontend curl http://backend:80/health
```

## 💾 Volumes and Data Persistence

### Volume Types

#### Named Volumes (Recommended for Production)
```yaml
volumes:
  postgres_data:
    driver: local
  backend_logs:
    driver: local
```

#### Bind Mounts (Development)
```yaml
volumes:
  - ./backend:/app/src:ro  # Read-only source code
  - ./frontend:/app/src:ro # Read-only source code
  - ./data:/app/data       # Read-write data
```

### Data Management

#### Backup Volumes
```bash
# Backup PostgreSQL data
docker run --rm \
  -v feedbackspark_postgres_data:/data \
  -v $(pwd)/backup:/backup \
  alpine tar czf /backup/postgres_backup_$(date +%Y%m%d).tar.gz -C /data .

# Restore PostgreSQL data
docker run --rm \
  -v feedbackspark_postgres_data:/data \
  -v $(pwd)/backup:/backup \
  alpine tar xzf /backup/postgres_backup_20231201.tar.gz -C /data
```

#### Volume Operations
```bash
# List volumes
docker volume ls

# Inspect volume
docker volume inspect feedbackspark_postgres_data

# Remove volume
docker volume rm feedbackspark_postgres_data

# Prune unused volumes
docker volume prune
```

## ⚙️ Environment Variables

### Development Environment
```env
# .env.development
COMPOSE_PROJECT_NAME=feedbackspark-dev
DB_NAME=feedbackspark_dev
DB_USER=postgres
DB_PASSWORD=password
JWT_SECRET=development-jwt-secret-key-minimum-32-characters
API_URL=http://localhost:5000
```

### Production Environment
```env
# .env.production
COMPOSE_PROJECT_NAME=feedbackspark-prod
DB_NAME=feedbackspark
DB_USER=app_user
DB_PASSWORD=secure_production_password
JWT_SECRET=production-jwt-secret-key-minimum-32-characters-very-secure
API_URL=https://api.yourdomain.com
```

### Loading Environment Files
```bash
# Use specific environment file
docker-compose --env-file .env.production up

# Override with multiple files
docker-compose --env-file .env --env-file .env.local up
```

## 🔍 Troubleshooting

### Common Issues

#### 1. Port Already in Use
```bash
# Check what's using the port
netstat -ano | findstr :3000  # Windows
lsof -i :3000                 # macOS/Linux

# Change port in docker-compose.yml
ports:
  - "3001:3000"  # Use port 3001 instead
```

#### 2. Container Won't Start
```bash
# Check container logs
docker-compose logs backend

# Check container status
docker-compose ps

# Inspect container
docker inspect feedbackspark-backend

# Check resource usage
docker stats
```

#### 3. Database Connection Issues
```bash
# Check PostgreSQL logs
docker-compose logs postgres

# Test database connection
docker-compose exec postgres pg_isready -U postgres

# Connect to database manually
docker-compose exec postgres psql -U postgres -d feedbackspark_dev

# Check network connectivity
docker-compose exec backend ping postgres
```

#### 4. Build Failures
```bash
# Build with verbose output
docker-compose build --progress=plain

# Build without cache
docker-compose build --no-cache

# Check Dockerfile syntax
docker build --dry-run ./backend
```

#### 5. Volume Permission Issues
```bash
# Fix volume permissions (Linux/macOS)
sudo chown -R $USER:$USER ./data

# Run container as current user
docker-compose run --user $(id -u):$(id -g) backend bash
```

### Performance Optimization

#### 1. Resource Limits
```yaml
services:
  backend:
    deploy:
      resources:
        limits:
          cpus: '1.0'
          memory: 1G
        reservations:
          cpus: '0.5'
          memory: 512M
```

#### 2. Health Checks
```yaml
services:
  backend:
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:80/health"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 40s
```

#### 3. Multi-stage Builds
Use multi-stage Dockerfiles to reduce image size and improve build performance.

### Debugging

#### 1. Interactive Debugging
```bash
# Start container with shell
docker-compose run backend bash
docker-compose run frontend sh

# Attach to running container
docker-compose exec backend bash

# Debug with specific command
docker-compose run --rm backend dotnet --info
```

#### 2. Log Analysis
```bash
# Search logs for errors
docker-compose logs backend | grep ERROR

# Export logs to file
docker-compose logs > application.log

# Monitor logs in real-time
docker-compose logs -f --tail=50
```

### Getting Help

If you encounter issues not covered here:

1. Check Docker and Docker Compose versions
2. Review container logs for error messages
3. Verify environment variables are set correctly
4. Test individual components outside Docker
5. Check the [main documentation](../README.md) for additional troubleshooting
6. Create an issue with:
   - Docker version and OS information
   - Complete error messages
   - Docker Compose configuration
   - Steps to reproduce the issue

## 📚 Additional Resources

- [Docker Documentation](https://docs.docker.com/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [Node.js Docker Images](https://hub.docker.com/_/node)
- [PostgreSQL Docker Images](https://hub.docker.com/_/postgres)
