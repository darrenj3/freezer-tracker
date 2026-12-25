@echo off
setlocal

set "PROJECT=%~dp0FreezerTracker\FreezerTracker.csproj"

echo Building FreezerTracker...
dotnet build "%PROJECT%" %*
set "EXIT_CODE=%ERRORLEVEL%"

if not "%EXIT_CODE%"=="0" (
    echo Build failed with exit code %EXIT_CODE%.
)

pause
exit /b %EXIT_CODE%
