@echo off
echo Verifying FeedbackSpark project setup...
echo.

echo Checking project structure...
if exist "backend\FeedbackSpark.sln" (
    echo ✓ Backend solution file found
) else (
    echo ✗ Backend solution file missing
)

if exist "frontend\package.json" (
    echo ✓ Frontend package.json found
) else (
    echo ✗ Frontend package.json missing
)

if exist "docker-compose.yml" (
    echo ✓ Docker compose file found
) else (
    echo ✗ Docker compose file missing
)

if exist ".gitignore" (
    echo ✓ .gitignore file found
) else (
    echo ✗ .gitignore file missing
)

if exist ".gitattributes" (
    echo ✓ .gitattributes file found
) else (
    echo ✗ .gitattributes file missing
)

if exist "README.md" (
    echo ✓ README.md file found
) else (
    echo ✗ README.md file missing
)

echo.
echo Checking git repository...
if exist ".git" (
    echo ✓ Git repository initialized
    git status --porcelain > nul 2>&1
    if %errorlevel% equ 0 (
        echo ✓ Git is working properly
    ) else (
        echo ✗ Git repository may have issues
    )
) else (
    echo ✗ Git repository not initialized
    echo   Run: git init
)

echo.
echo Project verification complete!
echo.
echo To get started:
echo 1. Initialize git if not done: git init
echo 2. Add all files: git add .
echo 3. Create initial commit: git commit -m "Initial commit"
echo 4. Follow README.md for development setup

pause
