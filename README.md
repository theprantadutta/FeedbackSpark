# FeedbackSpark

A complete full-stack SaaS application for collecting customer feedback with beautiful forms and real-time analytics.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Development Setup](#development-setup)
- [Running the Application](#running-the-application)
- [Build & Deployment](#build--deployment)
- [Docker Setup](#docker-setup)
- [API Documentation](#api-documentation)
- [Project Structure](#project-structure)
- [Contributing](#contributing)
- [License](#license)

## 🎯 Overview

FeedbackSpark is a modern, full-stack SaaS platform designed to help businesses collect, manage, and analyze customer feedback efficiently. Built with cutting-edge technologies, it provides a seamless experience for both administrators and end-users.

### Key Capabilities
- **Form Builder**: Intuitive drag-and-drop form creation
- **Public Widgets**: Embeddable feedback forms for websites
- **Real-time Dashboard**: Live analytics and insights
- **Multi-tenant Architecture**: Support for multiple organizations
- **Responsive Design**: Optimized for all devices
- **API-first Design**: RESTful API with comprehensive documentation

## ✨ Features

- 🚀 **Easy Setup**: Create feedback forms in minutes with intuitive form builder
- 📊 **Real-time Analytics**: Get instant insights with beautiful charts and metrics
- 👥 **Team Collaboration**: Work together with your team (Team plan feature)
- 🔒 **Secure & Private**: Enterprise-grade security with JWT authentication
- 📱 **Responsive Design**: Works seamlessly on desktop, tablet, and mobile
- 🎨 **Customizable**: Brand your forms to match your company style
- 🔗 **Easy Integration**: Embed forms anywhere with simple script tags
- 📈 **Advanced Analytics**: Track response rates, sentiment, and trends
- 🌐 **Public Access**: Share forms via direct links or embed codes
- ⚡ **High Performance**: Optimized for speed and scalability

## 🏗️ Architecture

FeedbackSpark follows a modern, scalable architecture pattern:

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Frontend      │    │   Backend API   │    │   Database      │
│   (Next.js)     │◄──►│   (.NET 8)      │◄──►│   (PostgreSQL)  │
│                 │    │                 │    │                 │
│ - React UI      │    │ - REST API      │    │ - User Data     │
│ - TypeScript    │    │ - JWT Auth      │    │ - Forms         │
│ - Tailwind CSS  │    │ - EF Core       │    │ - Feedback      │
│ - State Mgmt    │    │ - Validation    │    │ - Analytics     │
└─────────────────┘    └─────────────────┘    └─────────────────┘
```

### Design Principles
- **Separation of Concerns**: Clear boundaries between presentation, business logic, and data
- **API-First**: Backend designed as a RESTful API that can serve multiple clients
- **Responsive Design**: Mobile-first approach with progressive enhancement
- **Security by Design**: Authentication, authorization, and data protection built-in
- **Scalability**: Designed to handle growth in users and data volume

## 🛠️ Technology Stack

### Backend (.NET 8)
- **Framework**: ASP.NET Core 8.0 Web API
- **ORM**: Entity Framework Core 8.0
- **Database**: PostgreSQL 15+
- **Authentication**: JWT Bearer tokens
- **Documentation**: Swagger/OpenAPI 3.0
- **Validation**: FluentValidation
- **Logging**: Serilog
- **Testing**: xUnit, Moq, FluentAssertions

### Frontend (Next.js 14)
- **Framework**: Next.js 14 with App Router
- **Language**: TypeScript 5+
- **Styling**: Tailwind CSS 3.3+
- **State Management**: Zustand 4.4+
- **Data Fetching**: TanStack Query (React Query) 5.0+
- **Forms**: React Hook Form 7.47+
- **Icons**: Lucide React
- **HTTP Client**: Axios

### Infrastructure & DevOps
- **Containerization**: Docker & Docker Compose
- **Reverse Proxy**: Nginx (production)
- **Process Management**: PM2 (Node.js)
- **Environment**: Environment-based configuration
- **Version Control**: Git with conventional commits

## 📋 Prerequisites

Before setting up FeedbackSpark, ensure you have the following installed:

### Required Software
- **Node.js**: Version 20.0.0 or higher
  - Download from [nodejs.org](https://nodejs.org/)
  - Verify: `node --version` and `npm --version`
- **.NET SDK**: Version 8.0 or higher
  - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
  - Verify: `dotnet --version`
- **PostgreSQL**: Version 15.0 or higher
  - Download from [postgresql.org](https://www.postgresql.org/download/)
  - Verify: `psql --version`
- **Git**: Latest version
  - Download from [git-scm.com](https://git-scm.com/)
  - Verify: `git --version`

### Optional Tools
- **Docker**: For containerized development
  - Download from [docker.com](https://www.docker.com/get-started)
- **Visual Studio Code**: Recommended IDE
  - Download from [code.visualstudio.com](https://code.visualstudio.com/)
- **Postman**: For API testing
  - Download from [postman.com](https://www.postman.com/)

### System Requirements
- **OS**: Windows 10+, macOS 10.15+, or Linux (Ubuntu 20.04+)
- **RAM**: Minimum 8GB, Recommended 16GB
- **Storage**: At least 2GB free space
- **Network**: Internet connection for package downloads

## 🚀 Quick Start

Get FeedbackSpark running in under 5 minutes:

### 1. Clone the Repository
```bash
git clone [your-repository-url]
cd FeedbackSpark
```

### 2. Setup Environment Files
```bash
# Backend environment
cp backend/.env.example backend/.env

# Frontend environment
cp frontend/.env.local.example frontend/.env.local
```

### 3. Start with Docker (Recommended)
```bash
docker-compose up --build
```

### 4. Access the Application
- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:5000
- **API Documentation**: http://localhost:5000/swagger

## 📖 Development Setup

For detailed development setup instructions, see our comprehensive guides:

### 📚 Documentation
- **[Development Setup](./docs/DEVELOPMENT_SETUP.md)** - Complete development environment setup
- **[Running the Application](./docs/RUNNING.md)** - How to run in development and production
- **[Build & Deployment](./docs/DEPLOYMENT.md)** - Building and deploying to various platforms
- **[Docker Guide](./docs/DOCKER.md)** - Comprehensive Docker and containerization guide
- **[API Documentation](./docs/API.md)** - Complete REST API reference
- **[Project Structure](./docs/PROJECT_STRUCTURE.md)** - Detailed project organization guide

### 🚀 Quick Links
- [Prerequisites & System Requirements](./docs/DEVELOPMENT_SETUP.md#prerequisites-verification)
- [Backend Setup (.NET 8)](./docs/DEVELOPMENT_SETUP.md#backend-setup-net-8)
- [Frontend Setup (Next.js 14)](./docs/DEVELOPMENT_SETUP.md#frontend-setup-nextjs-14)
- [Database Setup (PostgreSQL)](./docs/DEVELOPMENT_SETUP.md#database-setup-postgresql)
- [Docker Development](./docs/DOCKER.md#development-with-docker)
- [Production Deployment](./docs/DEPLOYMENT.md#production-builds)

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Copy the environment file:
   ```bash
   cp .env.example .env
   ```

3. Update the database connection string in `appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=feedbackspark_dev;Username=postgres;Password=your_password"
     }
   }
   ```

4. Restore packages and run the API:
   ```bash
   dotnet restore
   dotnet run --project FeedbackSpark.API
   ```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Copy the environment file:
   ```bash
   cp .env.local.example .env.local
   ```

4. Update the API URL in `.env.local`:
   ```
   NEXT_PUBLIC_API_URL=http://localhost:5000
   ```

5. Start the development server:
   ```bash
   npm run dev
   ```

The frontend will be available at `http://localhost:3000`.

### Database Setup

1. Create a PostgreSQL database:
   ```sql
   CREATE DATABASE feedbackspark_dev;
   ```

2. The database schema will be automatically created when you first run the API.

## Project Structure

```
feedbackspark/
├── backend/
│   ├── FeedbackSpark.API/          # Web API controllers and configuration
│   ├── FeedbackSpark.Core/         # Domain models, DTOs, and interfaces
│   ├── FeedbackSpark.Data/         # Entity Framework and repositories
│   └── FeedbackSpark.Tests/        # Unit and integration tests
├── frontend/
│   ├── app/                        # Next.js app directory
│   ├── components/                 # Reusable React components
│   ├── lib/                        # Utilities and API client
│   └── public/                     # Static assets
├── docker/                         # Docker configuration
├── docs/                           # Documentation
└── .github/workflows/              # CI/CD pipelines
```

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register a new user
- `POST /api/auth/login` - Login user
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password

### Forms
- `GET /api/forms` - Get user's forms
- `POST /api/forms` - Create a new form
- `GET /api/forms/{id}` - Get form details
- `PUT /api/forms/{id}` - Update form
- `DELETE /api/forms/{id}` - Delete form
- `GET /api/forms/p/{publicId}` - Get public form (no auth)

### Feedback
- `POST /api/feedback/submit/{publicId}` - Submit feedback (no auth)
- `GET /api/feedback/forms/{formId}` - Get form feedback
- `DELETE /api/feedback/{feedbackId}` - Delete feedback

## Environment Variables

### Backend (.env)
```
DB_HOST=localhost
DB_PORT=5432
DB_NAME=feedbackspark
DB_USER=postgres
DB_PASSWORD=password
JWT_SECRET=your-super-secret-jwt-key
```

### Frontend (.env.local)
```
NEXT_PUBLIC_API_URL=http://localhost:5000
```

## Deployment

### Using Docker

1. Build and run with Docker Compose:
   ```bash
   docker-compose up --build
   ```

### Manual Deployment

#### Backend
1. Publish the application:
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. Deploy to your server and configure the connection string.

#### Frontend
1. Build the application:
   ```bash
   npm run build
   ```

2. Deploy the `out` directory to your hosting provider.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Support

For support, email support@feedbackspark.com or create an issue in this repository.
