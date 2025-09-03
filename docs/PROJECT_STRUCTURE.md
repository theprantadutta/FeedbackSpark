# Project Structure

Comprehensive guide to the FeedbackSpark project organization and architecture.

## 📋 Table of Contents

- [Overview](#overview)
- [Root Directory](#root-directory)
- [Backend Structure](#backend-structure)
- [Frontend Structure](#frontend-structure)
- [Documentation](#documentation)
- [Configuration Files](#configuration-files)
- [Development Tools](#development-tools)
- [Naming Conventions](#naming-conventions)

## 🎯 Overview

FeedbackSpark follows a clean, modular architecture with clear separation between frontend, backend, and infrastructure components. The project structure is designed for:

- **Maintainability**: Easy to understand and modify
- **Scalability**: Can grow with additional features
- **Separation of Concerns**: Clear boundaries between layers
- **Developer Experience**: Intuitive organization for team collaboration

## 📁 Root Directory

```
FeedbackSpark/
├── 📁 backend/                 # .NET 8 Web API
├── 📁 frontend/                # Next.js 14 application
├── 📁 docs/                    # Project documentation
├── 📁 docker/                  # Docker configurations
├── 📁 .github/                 # GitHub workflows and templates
├── 📄 docker-compose.yml       # Docker orchestration
├── 📄 docker-compose.prod.yml  # Production Docker config
├── 📄 README.md                # Main project documentation
├── 📄 .gitignore               # Git ignore patterns
├── 📄 .gitattributes           # Git file attributes
└── 📄 implementation_plan.md   # Original implementation plan
```

### Key Files
- **README.md**: Main project documentation and quick start guide
- **docker-compose.yml**: Development environment orchestration
- **implementation_plan.md**: Original project specification and requirements
- **.gitignore**: Comprehensive ignore patterns for .NET, Node.js, and IDEs
- **.gitattributes**: File handling configuration for cross-platform development

## 🔧 Backend Structure

```
backend/
├── 📁 FeedbackSpark.API/           # Web API project
│   ├── 📁 Controllers/             # API controllers
│   │   ├── AuthController.cs       # Authentication endpoints
│   │   ├── FormsController.cs      # Form management endpoints
│   │   └── FeedbackController.cs   # Feedback collection endpoints
│   ├── 📁 Middleware/              # Custom middleware
│   ├── 📁 Extensions/              # Service extensions
│   ├── Program.cs                  # Application entry point
│   ├── appsettings.json           # Configuration settings
│   ├── appsettings.Development.json # Development settings
│   └── FeedbackSpark.API.csproj   # Project file
├── 📁 FeedbackSpark.Core/          # Domain layer
│   ├── 📁 Entities/                # Domain models
│   │   ├── User.cs                 # User entity
│   │   ├── Form.cs                 # Form entity
│   │   ├── FeedbackEntry.cs        # Feedback entity
│   │   └── TeamMember.cs           # Team member entity
│   ├── 📁 DTOs/                    # Data transfer objects
│   │   ├── AuthDTOs.cs             # Authentication DTOs
│   │   ├── FormDTOs.cs             # Form-related DTOs
│   │   └── FeedbackDTOs.cs         # Feedback DTOs
│   ├── 📁 Interfaces/              # Service interfaces
│   │   ├── IAuthService.cs         # Authentication service interface
│   │   ├── IFormService.cs         # Form service interface
│   │   ├── IFeedbackService.cs     # Feedback service interface
│   │   └── IRepository.cs          # Generic repository interface
│   ├── 📁 Services/                # Business logic services
│   │   ├── AuthService.cs          # Authentication implementation
│   │   ├── FormService.cs          # Form management implementation
│   │   └── FeedbackService.cs      # Feedback processing implementation
│   └── FeedbackSpark.Core.csproj  # Project file
├── 📁 FeedbackSpark.Data/          # Data access layer
│   ├── FeedbackSparkDbContext.cs   # Entity Framework context
│   ├── Repository.cs               # Generic repository implementation
│   ├── 📁 Migrations/              # EF Core migrations
│   └── FeedbackSpark.Data.csproj   # Project file
├── 📁 FeedbackSpark.Tests/         # Test projects
│   ├── AuthServiceTests.cs         # Authentication service tests
│   ├── FormServiceTests.cs         # Form service tests
│   └── FeedbackSpark.Tests.csproj  # Test project file
├── FeedbackSpark.sln               # Solution file
├── Dockerfile                      # Docker configuration
├── .env.example                    # Environment variables template
└── README.md                       # Backend-specific documentation
```

### Backend Architecture Layers

#### 1. API Layer (FeedbackSpark.API)
- **Controllers**: Handle HTTP requests and responses
- **Middleware**: Cross-cutting concerns (authentication, logging, CORS)
- **Configuration**: Dependency injection, services setup
- **Validation**: Input validation and model binding

#### 2. Core Layer (FeedbackSpark.Core)
- **Entities**: Domain models representing business objects
- **DTOs**: Data transfer objects for API communication
- **Interfaces**: Contracts for services and repositories
- **Services**: Business logic implementation
- **Validation**: Business rules and constraints

#### 3. Data Layer (FeedbackSpark.Data)
- **DbContext**: Entity Framework database context
- **Repositories**: Data access implementations
- **Migrations**: Database schema changes
- **Configurations**: Entity configurations and relationships

#### 4. Test Layer (FeedbackSpark.Tests)
- **Unit Tests**: Individual component testing
- **Integration Tests**: End-to-end API testing
- **Mocking**: Test doubles for dependencies

## 🎨 Frontend Structure

```
frontend/
├── 📁 app/                         # Next.js App Router
│   ├── 📁 (auth)/                  # Authentication route group
│   │   ├── 📁 login/               # Login page
│   │   └── 📁 register/            # Registration page
│   ├── 📁 dashboard/               # Protected dashboard routes
│   │   ├── 📁 forms/               # Forms management
│   │   │   ├── 📁 [id]/            # Dynamic form details
│   │   │   ├── 📁 new/             # Create new form
│   │   │   └── page.tsx            # Forms list page
│   │   ├── 📁 settings/            # User settings
│   │   ├── layout.tsx              # Dashboard layout
│   │   └── page.tsx                # Dashboard home
│   ├── 📁 widget/                  # Public feedback widgets
│   │   └── 📁 [publicId]/          # Dynamic public form
│   ├── globals.css                 # Global styles
│   ├── layout.tsx                  # Root layout
│   ├── page.tsx                    # Landing page
│   └── providers.tsx               # App providers
├── 📁 components/                  # Reusable UI components
│   ├── 📁 ui/                      # Base UI components
│   │   ├── Button.tsx              # Button component
│   │   ├── Input.tsx               # Input component
│   │   ├── Modal.tsx               # Modal component
│   │   └── Card.tsx                # Card component
│   ├── 📁 forms/                   # Form-specific components
│   │   ├── FormBuilder.tsx         # Form creation component
│   │   ├── FormPreview.tsx         # Form preview component
│   │   └── FeedbackWidget.tsx      # Public feedback widget
│   ├── 📁 dashboard/               # Dashboard components
│   │   ├── Sidebar.tsx             # Navigation sidebar
│   │   ├── Header.tsx              # Dashboard header
│   │   └── StatsCard.tsx           # Statistics display
│   └── 📁 layout/                  # Layout components
│       ├── Navigation.tsx          # Main navigation
│       └── Footer.tsx              # Site footer
├── 📁 lib/                         # Utility libraries
│   ├── api.ts                      # API client configuration
│   ├── store.ts                    # State management (Zustand)
│   ├── utils.ts                    # Utility functions
│   ├── validations.ts              # Form validation schemas
│   └── constants.ts                # Application constants
├── 📁 hooks/                       # Custom React hooks
│   ├── useAuth.ts                  # Authentication hook
│   ├── useForms.ts                 # Forms management hook
│   └── useFeedback.ts              # Feedback operations hook
├── 📁 types/                       # TypeScript type definitions
│   ├── auth.ts                     # Authentication types
│   ├── forms.ts                    # Form-related types
│   ├── feedback.ts                 # Feedback types
│   └── api.ts                      # API response types
├── 📁 styles/                      # Additional styles
│   └── components.css              # Component-specific styles
├── 📁 public/                      # Static assets
│   ├── 📁 images/                  # Image assets
│   ├── 📁 icons/                   # Icon files
│   └── favicon.ico                 # Site favicon
├── package.json                    # Dependencies and scripts
├── next.config.js                  # Next.js configuration
├── tailwind.config.js              # Tailwind CSS configuration
├── tsconfig.json                   # TypeScript configuration
├── postcss.config.js               # PostCSS configuration
├── .env.local.example              # Environment variables template
├── Dockerfile                      # Docker configuration
└── README.md                       # Frontend-specific documentation
```

### Frontend Architecture Patterns

#### 1. App Router Structure
- **Route Groups**: Organize related routes (auth, dashboard)
- **Dynamic Routes**: Handle variable parameters [id], [publicId]
- **Layouts**: Shared UI components across route groups
- **Loading/Error**: Built-in loading and error handling

#### 2. Component Organization
- **UI Components**: Reusable, unstyled base components
- **Feature Components**: Business logic specific components
- **Layout Components**: Page structure and navigation
- **Page Components**: Route-specific implementations

#### 3. State Management
- **Zustand**: Global state for authentication and user data
- **React Query**: Server state management and caching
- **React Hook Form**: Form state and validation
- **Local State**: Component-specific state with useState

#### 4. Type Safety
- **TypeScript**: Full type coverage across the application
- **API Types**: Generated from backend DTOs
- **Component Props**: Strongly typed component interfaces
- **Utility Types**: Helper types for common patterns

## 📚 Documentation

```
docs/
├── DEVELOPMENT_SETUP.md            # Complete development setup guide
├── RUNNING.md                      # Running the application guide
├── DEPLOYMENT.md                   # Build and deployment guide
├── DOCKER.md                       # Docker and containerization guide
├── API.md                          # Complete API documentation
├── PROJECT_STRUCTURE.md            # This file
├── CONTRIBUTING.md                 # Contribution guidelines
├── CHANGELOG.md                    # Version history and changes
├── TROUBLESHOOTING.md              # Common issues and solutions
└── 📁 images/                      # Documentation images and diagrams
```

### Documentation Standards
- **Markdown Format**: All documentation in Markdown for consistency
- **Code Examples**: Syntax-highlighted code blocks with copy-paste commands
- **Cross-Platform**: Instructions for Windows, macOS, and Linux
- **Comprehensive**: Covers setup, development, deployment, and troubleshooting

## ⚙️ Configuration Files

### Root Level Configuration
```
├── .gitignore                      # Git ignore patterns
├── .gitattributes                  # Git file attributes
├── docker-compose.yml              # Development Docker setup
├── docker-compose.prod.yml         # Production Docker setup
├── .env.example                    # Environment variables template
└── .editorconfig                   # Editor configuration
```

### Backend Configuration
```
backend/
├── appsettings.json                # Base application settings
├── appsettings.Development.json    # Development overrides
├── appsettings.Production.json     # Production overrides
├── .env.example                    # Environment variables template
└── FeedbackSpark.sln               # Visual Studio solution
```

### Frontend Configuration
```
frontend/
├── next.config.js                  # Next.js configuration
├── tailwind.config.js              # Tailwind CSS configuration
├── tsconfig.json                   # TypeScript configuration
├── postcss.config.js               # PostCSS configuration
├── .env.local.example              # Environment variables template
├── .eslintrc.json                  # ESLint configuration
└── package.json                    # NPM configuration and scripts
```

## 🛠️ Development Tools

### IDE Configuration
```
.vscode/
├── settings.json                   # VS Code workspace settings
├── extensions.json                 # Recommended extensions
├── launch.json                     # Debug configurations
└── tasks.json                      # Build and test tasks
```

### Git Configuration
```
.github/
├── 📁 workflows/                   # GitHub Actions CI/CD
│   ├── build.yml                   # Build and test workflow
│   ├── deploy.yml                  # Deployment workflow
│   └── security.yml                # Security scanning
├── 📁 ISSUE_TEMPLATE/              # Issue templates
├── 📁 PULL_REQUEST_TEMPLATE/       # PR templates
├── CONTRIBUTING.md                 # Contribution guidelines
└── CODE_OF_CONDUCT.md              # Code of conduct
```

### Build and Deployment
```
docker/
├── 📁 nginx/                       # Nginx configuration
│   ├── nginx.conf                  # Main configuration
│   └── ssl/                        # SSL certificates
├── 📁 postgres/                    # PostgreSQL configuration
│   └── init-scripts/               # Database initialization
└── 📁 scripts/                     # Deployment scripts
    ├── build.sh                    # Build script
    ├── deploy.sh                   # Deployment script
    └── backup.sh                   # Backup script
```

## 📝 Naming Conventions

### File Naming
- **Components**: PascalCase (e.g., `FormBuilder.tsx`)
- **Pages**: lowercase with hyphens (e.g., `forgot-password`)
- **Utilities**: camelCase (e.g., `apiClient.ts`)
- **Constants**: UPPER_SNAKE_CASE (e.g., `API_ENDPOINTS.ts`)

### Directory Naming
- **Features**: lowercase (e.g., `dashboard`, `auth`)
- **Components**: lowercase (e.g., `components`, `ui`)
- **Utilities**: lowercase (e.g., `lib`, `utils`)

### Code Naming
- **Variables**: camelCase (e.g., `userName`, `isLoading`)
- **Functions**: camelCase (e.g., `getUserData`, `handleSubmit`)
- **Classes**: PascalCase (e.g., `UserService`, `FormBuilder`)
- **Interfaces**: PascalCase with 'I' prefix (e.g., `IUserService`)
- **Types**: PascalCase (e.g., `UserData`, `FormSettings`)

### Database Naming
- **Tables**: PascalCase (e.g., `Users`, `FeedbackEntries`)
- **Columns**: PascalCase (e.g., `UserId`, `CreatedAt`)
- **Indexes**: snake_case with prefix (e.g., `idx_users_email`)
- **Constraints**: snake_case with prefix (e.g., `fk_forms_user_id`)

## 🔄 Data Flow

### Request Flow
```
Frontend → API Controller → Service → Repository → Database
Frontend ← API Controller ← Service ← Repository ← Database
```

### Authentication Flow
```
User → Login → JWT Token → Protected Routes → API Calls → Database
```

### Feedback Submission Flow
```
Public Widget → Public API → Validation → Database → Analytics
```

This project structure provides a solid foundation for building, maintaining, and scaling the FeedbackSpark application while ensuring code quality, developer productivity, and system reliability.
