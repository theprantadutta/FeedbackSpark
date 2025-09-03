# Development Setup Guide

This guide provides detailed instructions for setting up the FeedbackSpark development environment.

## 📋 Table of Contents

- [Prerequisites Verification](#prerequisites-verification)
- [Project Setup](#project-setup)
- [Backend Setup (.NET 8)](#backend-setup-net-8)
- [Frontend Setup (Next.js 14)](#frontend-setup-nextjs-14)
- [Database Setup (PostgreSQL)](#database-setup-postgresql)
- [Environment Configuration](#environment-configuration)
- [IDE Configuration](#ide-configuration)
- [Troubleshooting](#troubleshooting)

## ✅ Prerequisites Verification

Before starting, verify all required software is installed:

```bash
# Check Node.js (should be 20.0.0+)
node --version
npm --version

# Check .NET SDK (should be 8.0.0+)
dotnet --version

# Check PostgreSQL (should be 15.0+)
psql --version

# Check Git
git --version

# Check Docker (optional)
docker --version
docker-compose --version
```

## 🚀 Project Setup

### 1. Clone and Initialize Repository

```bash
# Clone the repository
git clone [your-repository-url]
cd FeedbackSpark

# Initialize git (if not already done)
git init
git add .
git commit -m "feat: initial project setup"
```

### 2. Verify Project Structure

```bash
# Check project structure
tree -L 2
# or on Windows
dir /s /b | findstr /v "node_modules\|bin\|obj"
```

Expected structure:
```
FeedbackSpark/
├── backend/
│   ├── FeedbackSpark.API/
│   ├── FeedbackSpark.Core/
│   ├── FeedbackSpark.Data/
│   └── FeedbackSpark.Tests/
├── frontend/
│   ├── app/
│   ├── lib/
│   └── package.json
├── docker-compose.yml
└── README.md
```

## 🔧 Backend Setup (.NET 8)

### 1. Navigate to Backend Directory

```bash
cd backend
```

### 2. Restore NuGet Packages

```bash
# Restore all project dependencies
dotnet restore

# Verify restoration
dotnet list package
```

### 3. Build the Solution

```bash
# Build all projects
dotnet build

# Build specific project
dotnet build FeedbackSpark.API/FeedbackSpark.API.csproj
```

### 4. Verify Backend Setup

```bash
# Check if build was successful
dotnet build --verbosity normal

# Run tests to verify setup
dotnet test
```

### 5. Install Development Tools (Optional)

```bash
# Install Entity Framework CLI tools
dotnet tool install --global dotnet-ef

# Verify EF tools installation
dotnet ef --version
```

## 🎨 Frontend Setup (Next.js 14)

### 1. Navigate to Frontend Directory

```bash
cd frontend
```

### 2. Install Dependencies

```bash
# Install all npm packages
npm install

# Alternative: Use yarn
yarn install

# Alternative: Use pnpm
pnpm install
```

### 3. Verify Installation

```bash
# Check installed packages
npm list --depth=0

# Check for vulnerabilities
npm audit

# Fix vulnerabilities if any
npm audit fix
```

### 4. Build Frontend (Optional)

```bash
# Build for development verification
npm run build

# Check build output
ls -la .next/
```

## 🗄️ Database Setup (PostgreSQL)

### 1. Install PostgreSQL

#### Windows
```bash
# Download from postgresql.org or use chocolatey
choco install postgresql

# Start PostgreSQL service
net start postgresql-x64-15
```

#### macOS
```bash
# Using Homebrew
brew install postgresql@15
brew services start postgresql@15
```

#### Linux (Ubuntu/Debian)
```bash
# Install PostgreSQL
sudo apt update
sudo apt install postgresql postgresql-contrib

# Start PostgreSQL service
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### 2. Create Database and User

```bash
# Connect to PostgreSQL as superuser
sudo -u postgres psql

# Or on Windows
psql -U postgres
```

```sql
-- Create database
CREATE DATABASE feedbackspark_dev;

-- Create user (optional, for security)
CREATE USER feedbackspark_user WITH PASSWORD 'your_secure_password';

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE feedbackspark_dev TO feedbackspark_user;

-- Exit psql
\q
```

### 3. Test Database Connection

```bash
# Test connection with new user
psql -h localhost -U feedbackspark_user -d feedbackspark_dev

# Or with default postgres user
psql -h localhost -U postgres -d feedbackspark_dev
```

### 4. Configure Connection String

Update the connection string in `backend/FeedbackSpark.API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=feedbackspark_dev;Username=feedbackspark_user;Password=your_secure_password"
  }
}
```

## ⚙️ Environment Configuration

### 1. Backend Environment Setup

Create `backend/.env` file:

```bash
# Copy example file
cp backend/.env.example backend/.env
```

Edit `backend/.env`:
```env
# Database Configuration
DB_HOST=localhost
DB_PORT=5432
DB_NAME=feedbackspark_dev
DB_USER=feedbackspark_user
DB_PASSWORD=your_secure_password

# JWT Configuration
JWT_SECRET=your-super-secret-jwt-key-that-should-be-at-least-32-characters-long

# Email Configuration (for future use)
EMAIL_PROVIDER=sendgrid
EMAIL_API_KEY=your-sendgrid-api-key
EMAIL_FROM=noreply@feedbackspark.com
```

### 2. Frontend Environment Setup

Create `frontend/.env.local` file:

```bash
# Copy example file
cp frontend/.env.local.example frontend/.env.local
```

Edit `frontend/.env.local`:
```env
# API Configuration
NEXT_PUBLIC_API_URL=http://localhost:5000

# Stripe Configuration (for future use)
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_your_stripe_publishable_key
```

### 3. Verify Environment Configuration

```bash
# Backend: Check if environment variables are loaded
cd backend
dotnet run --project FeedbackSpark.API --environment Development

# Frontend: Check if environment variables are loaded
cd frontend
npm run dev
```

## 🛠️ IDE Configuration

### Visual Studio Code Setup

#### 1. Install Recommended Extensions

Create `.vscode/extensions.json`:
```json
{
  "recommendations": [
    "ms-dotnettools.csharp",
    "ms-dotnettools.vscode-dotnet-runtime",
    "bradlc.vscode-tailwindcss",
    "esbenp.prettier-vscode",
    "ms-vscode.vscode-typescript-next",
    "formulahendry.auto-rename-tag",
    "christian-kohler.path-intellisense"
  ]
}
```

#### 2. Configure Workspace Settings

Create `.vscode/settings.json`:
```json
{
  "editor.formatOnSave": true,
  "editor.defaultFormatter": "esbenp.prettier-vscode",
  "typescript.preferences.importModuleSpecifier": "relative",
  "tailwindCSS.includeLanguages": {
    "typescript": "javascript",
    "typescriptreact": "javascript"
  },
  "files.exclude": {
    "**/node_modules": true,
    "**/bin": true,
    "**/obj": true,
    "**/.next": true
  }
}
```

#### 3. Configure Debug Settings

Create `.vscode/launch.json`:
```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch (web)",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/backend/FeedbackSpark.API/bin/Debug/net8.0/FeedbackSpark.API.dll",
      "args": [],
      "cwd": "${workspaceFolder}/backend/FeedbackSpark.API",
      "stopAtEntry": false,
      "serverReadyAction": {
        "action": "openExternally",
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
      },
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  ]
}
```

## 🔍 Troubleshooting

### Common Issues and Solutions

#### 1. Port Already in Use
```bash
# Check what's using port 5000 (backend)
netstat -ano | findstr :5000  # Windows
lsof -i :5000                 # macOS/Linux

# Check what's using port 3000 (frontend)
netstat -ano | findstr :3000  # Windows
lsof -i :3000                 # macOS/Linux

# Kill process if needed
taskkill /PID <PID> /F        # Windows
kill -9 <PID>                # macOS/Linux
```

#### 2. Database Connection Issues
```bash
# Check PostgreSQL service status
systemctl status postgresql   # Linux
brew services list | grep postgresql  # macOS
sc query postgresql-x64-15   # Windows

# Test connection manually
psql -h localhost -U postgres -d feedbackspark_dev
```

#### 3. Node.js Version Issues
```bash
# Check current version
node --version

# Install Node Version Manager (nvm)
# Windows: Download from github.com/coreybutler/nvm-windows
# macOS/Linux: curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.39.0/install.sh | bash

# Install and use Node.js 20
nvm install 20
nvm use 20
```

#### 4. .NET SDK Issues
```bash
# Check installed SDKs
dotnet --list-sdks

# Check runtime versions
dotnet --list-runtimes

# Clear NuGet cache if needed
dotnet nuget locals all --clear
```

#### 5. Package Installation Issues
```bash
# Clear npm cache
npm cache clean --force

# Delete node_modules and reinstall
rm -rf node_modules package-lock.json
npm install

# For .NET, clear packages
dotnet clean
dotnet restore
```

### Getting Help

If you encounter issues not covered here:

1. Check the [main README.md](../README.md) for additional information
2. Review the [Docker documentation](./DOCKER.md) for containerized setup
3. Check the [API documentation](./API.md) for backend-specific issues
4. Create an issue in the project repository with:
   - Your operating system and version
   - Node.js and .NET versions
   - Complete error messages
   - Steps to reproduce the issue

## ✅ Verification Checklist

After completing the setup, verify everything works:

- [ ] Backend builds without errors: `dotnet build`
- [ ] Frontend builds without errors: `npm run build`
- [ ] Database connection works
- [ ] Environment variables are loaded correctly
- [ ] All tests pass: `dotnet test`
- [ ] Development servers start successfully
- [ ] API endpoints respond correctly
- [ ] Frontend can communicate with backend

## 🎉 Next Steps

Once development setup is complete:

1. Read the [Running the Application](./RUNNING.md) guide
2. Review the [API Documentation](./API.md)
3. Check out the [Build and Deployment](./DEPLOYMENT.md) guide
4. Explore the [Docker Setup](./DOCKER.md) for containerized development
