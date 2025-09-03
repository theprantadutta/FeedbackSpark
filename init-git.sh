#!/bin/bash

echo "Initializing Git repository for FeedbackSpark..."

git init
git config user.name "FeedbackSpark Developer"
git config user.email "developer@feedbackspark.com"

echo "Adding all files..."
git add .

echo "Creating initial commit..."
git commit -m "feat: Initial commit - Complete FeedbackSpark application

- Backend: .NET 8 Web API with Entity Framework Core
- Frontend: Next.js 14 with TypeScript and Tailwind CSS
- Database: PostgreSQL with proper schema design
- Authentication: JWT-based auth system
- Features: Form creation, feedback collection, dashboard
- Docker: Complete containerization setup
- Documentation: Comprehensive README and setup guides

This is a complete full-stack SaaS application for collecting
customer feedback with beautiful forms and real-time analytics."

echo "Git repository initialized successfully!"
echo ""
echo "To add a remote repository, run:"
echo "git remote add origin [your-repository-url]"
echo "git branch -M main"
echo "git push -u origin main"
