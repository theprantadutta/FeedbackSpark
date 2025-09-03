# Running the Application

This guide provides detailed instructions for running FeedbackSpark in development and production environments.

## 📋 Table of Contents

- [Development Mode](#development-mode)
- [Production Mode](#production-mode)
- [Docker Setup](#docker-setup)
- [Environment Modes](#environment-modes)
- [Accessing the Application](#accessing-the-application)
- [Monitoring and Logs](#monitoring-and-logs)
- [Troubleshooting](#troubleshooting)

## 🚀 Development Mode

### Prerequisites
- Complete the [Development Setup](./DEVELOPMENT_SETUP.md) first
- Ensure PostgreSQL is running
- Verify environment files are configured

### Option 1: Run Services Separately

#### 1. Start the Backend API

```bash
# Navigate to backend directory
cd backend

# Run the API in development mode
dotnet run --project FeedbackSpark.API

# Alternative: Run with specific environment
dotnet run --project FeedbackSpark.API --environment Development

# Alternative: Run with hot reload
dotnet watch run --project FeedbackSpark.API
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

#### 2. Start the Frontend (New Terminal)

```bash
# Navigate to frontend directory
cd frontend

# Run the Next.js development server
npm run dev

# Alternative: Use yarn
yarn dev

# Alternative: Use pnpm
pnpm dev
```

**Expected Output:**
```
   ▲ Next.js 14.0.0
   - Local:        http://localhost:3000
   - Environments: .env.local

 ✓ Ready in 2.1s
```

### Option 2: Run with Scripts

Create convenience scripts for easier development:

#### Windows (`run-dev.bat`)
```batch
@echo off
echo Starting FeedbackSpark Development Environment...

start "Backend API" cmd /k "cd backend && dotnet watch run --project FeedbackSpark.API"
timeout /t 5
start "Frontend" cmd /k "cd frontend && npm run dev"

echo Both services are starting...
echo Backend: http://localhost:5000
echo Frontend: http://localhost:3000
echo API Docs: http://localhost:5000/swagger
```

#### Unix/Linux (`run-dev.sh`)
```bash
#!/bin/bash
echo "Starting FeedbackSpark Development Environment..."

# Start backend in background
cd backend
dotnet watch run --project FeedbackSpark.API &
BACKEND_PID=$!

# Wait for backend to start
sleep 5

# Start frontend in background
cd ../frontend
npm run dev &
FRONTEND_PID=$!

echo "Both services are starting..."
echo "Backend: http://localhost:5000"
echo "Frontend: http://localhost:3000"
echo "API Docs: http://localhost:5000/swagger"
echo ""
echo "Press Ctrl+C to stop all services"

# Wait for user interrupt
trap "kill $BACKEND_PID $FRONTEND_PID; exit" INT
wait
```

### Option 3: Use Docker Compose (Recommended)

```bash
# Start all services with Docker
docker-compose up --build

# Run in detached mode
docker-compose up -d --build

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

## 🏭 Production Mode

### 1. Build Backend for Production

```bash
cd backend

# Build in Release mode
dotnet build --configuration Release

# Publish the application
dotnet publish FeedbackSpark.API/FeedbackSpark.API.csproj \
  --configuration Release \
  --output ./publish \
  --self-contained false

# Run the published application
cd publish
dotnet FeedbackSpark.API.dll
```

### 2. Build Frontend for Production

```bash
cd frontend

# Build the Next.js application
npm run build

# Start the production server
npm start

# Alternative: Export static files (if using static export)
npm run build && npm run export
```

### 3. Production Environment Variables

Create production environment files:

#### Backend (`appsettings.Production.json`)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=your-prod-db;Database=feedbackspark;Username=prod_user;Password=secure_password"
  },
  "JWT": {
    "Secret": "your-production-jwt-secret-key-should-be-very-secure"
  },
  "AllowedHosts": "yourdomain.com,www.yourdomain.com"
}
```

#### Frontend (`.env.production`)
```env
NEXT_PUBLIC_API_URL=https://api.yourdomain.com
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_live_your_live_stripe_key
```

## 🐳 Docker Setup

### Development with Docker

```bash
# Build and run development environment
docker-compose -f docker-compose.yml -f docker-compose.dev.yml up --build

# Run specific service
docker-compose up postgres
docker-compose up backend
docker-compose up frontend
```

### Production with Docker

```bash
# Build and run production environment
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up --build

# Scale services
docker-compose up --scale backend=2 --scale frontend=2
```

### Docker Commands Reference

```bash
# View running containers
docker ps

# View logs for specific service
docker-compose logs backend
docker-compose logs frontend
docker-compose logs postgres

# Execute commands in running container
docker-compose exec backend bash
docker-compose exec frontend sh
docker-compose exec postgres psql -U postgres

# Restart specific service
docker-compose restart backend

# Rebuild specific service
docker-compose build backend
docker-compose up -d backend

# Clean up
docker-compose down --volumes --remove-orphans
docker system prune -a
```

## 🌍 Environment Modes

### Development Environment
- **Backend**: `ASPNETCORE_ENVIRONMENT=Development`
- **Frontend**: `NODE_ENV=development`
- **Features**: Hot reload, detailed logging, Swagger UI, CORS enabled
- **Database**: Local PostgreSQL with development data

### Staging Environment
- **Backend**: `ASPNETCORE_ENVIRONMENT=Staging`
- **Frontend**: `NODE_ENV=production`
- **Features**: Production build, limited logging, real database
- **Database**: Staging PostgreSQL with production-like data

### Production Environment
- **Backend**: `ASPNETCORE_ENVIRONMENT=Production`
- **Frontend**: `NODE_ENV=production`
- **Features**: Optimized build, minimal logging, security headers
- **Database**: Production PostgreSQL with live data

## 🌐 Accessing the Application

### Development URLs
- **Frontend Application**: http://localhost:3000
- **Backend API**: http://localhost:5000
- **API Documentation**: http://localhost:5000/swagger
- **Database**: localhost:5432

### Key Application Routes

#### Public Routes
- `/` - Landing page
- `/auth/login` - User login
- `/auth/register` - User registration
- `/widget/{publicId}` - Public feedback form

#### Protected Routes (Requires Authentication)
- `/dashboard` - Main dashboard
- `/dashboard/forms` - Forms management
- `/dashboard/forms/new` - Create new form
- `/dashboard/forms/{id}` - Form details and feedback
- `/dashboard/settings` - User settings

#### API Endpoints
- `GET /api/forms` - List user forms
- `POST /api/forms` - Create new form
- `GET /api/forms/p/{publicId}` - Get public form
- `POST /api/feedback/submit/{publicId}` - Submit feedback
- `POST /api/auth/login` - User authentication
- `POST /api/auth/register` - User registration

### Testing the Application

#### 1. Test Backend API
```bash
# Test health endpoint
curl http://localhost:5000/health

# Test authentication
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"password123"}'

# Test with authentication token
curl -X GET http://localhost:5000/api/forms \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

#### 2. Test Frontend
- Open http://localhost:3000
- Register a new account
- Create a feedback form
- Test the public form submission
- Verify dashboard analytics

## 📊 Monitoring and Logs

### Backend Logs
```bash
# View real-time logs
dotnet run --project FeedbackSpark.API --verbosity normal

# With Docker
docker-compose logs -f backend

# Log files location (if configured)
tail -f logs/feedbackspark-*.log
```

### Frontend Logs
```bash
# Development console logs
npm run dev

# Build logs
npm run build

# With Docker
docker-compose logs -f frontend
```

### Database Logs
```bash
# PostgreSQL logs
docker-compose logs postgres

# Connect to database for manual inspection
docker-compose exec postgres psql -U postgres -d feedbackspark
```

### Performance Monitoring
```bash
# Check resource usage
docker stats

# Monitor API response times
curl -w "@curl-format.txt" -o /dev/null -s http://localhost:5000/api/forms
```

## 🔧 Troubleshooting

### Common Issues

#### 1. Port Conflicts
```bash
# Check if ports are in use
netstat -ano | findstr :3000  # Windows
netstat -ano | findstr :5000  # Windows
lsof -i :3000                 # macOS/Linux
lsof -i :5000                 # macOS/Linux

# Change ports if needed
# Frontend: Update package.json scripts
"dev": "next dev -p 3001"

# Backend: Update launchSettings.json or use environment variable
export ASPNETCORE_URLS="http://localhost:5001"
```

#### 2. Database Connection Issues
```bash
# Check PostgreSQL status
docker-compose ps postgres

# Test database connection
docker-compose exec postgres psql -U postgres -c "SELECT version();"

# Reset database
docker-compose down -v
docker-compose up postgres
```

#### 3. CORS Issues
```bash
# Check CORS configuration in backend
# Verify frontend URL is in allowed origins
# Update appsettings.json if needed
```

#### 4. Environment Variable Issues
```bash
# Check if environment files exist
ls -la backend/.env
ls -la frontend/.env.local

# Verify environment variables are loaded
# Backend: Check startup logs
# Frontend: Check browser console
```

### Performance Issues

#### 1. Slow API Responses
- Check database query performance
- Review Entity Framework query logs
- Monitor database connection pool

#### 2. Slow Frontend Loading
- Check bundle size: `npm run build`
- Analyze with Next.js bundle analyzer
- Optimize images and assets

#### 3. Memory Issues
- Monitor Docker container memory usage
- Check for memory leaks in application logs
- Adjust Docker memory limits if needed

### Getting Help

If issues persist:
1. Check application logs for detailed error messages
2. Review the [Development Setup](./DEVELOPMENT_SETUP.md) guide
3. Consult the [Docker documentation](./DOCKER.md)
4. Create an issue with:
   - Environment details (OS, versions)
   - Complete error messages
   - Steps to reproduce
   - Log outputs

## ✅ Health Checks

Verify everything is running correctly:

```bash
# Backend health
curl http://localhost:5000/health

# Frontend accessibility
curl http://localhost:3000

# Database connectivity
docker-compose exec postgres pg_isready

# All services status
docker-compose ps
```

## 🎉 Next Steps

Once the application is running:
1. Explore the [API Documentation](./API.md)
2. Review the [Build and Deployment](./DEPLOYMENT.md) guide
3. Check the [Docker Setup](./DOCKER.md) for advanced configurations
4. Read about [Contributing](../CONTRIBUTING.md) to the project
