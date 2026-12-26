@echo off
setlocal

set "PROJECT=%~dp0FreezerTracker\FreezerTracker.csproj"
set "URL=http://localhost:5275/"

echo Building FreezerTracker...
dotnet build "%PROJECT%"
set "BUILD_EXIT=%ERRORLEVEL%"
if not "%BUILD_EXIT%"=="0" (
    echo Build failed with exit code %BUILD_EXIT%.
    pause
    exit /b %BUILD_EXIT%
)

echo Launching FreezerTracker at %URL%...
start /b "" powershell -NoProfile -NonInteractive -Command "for ($i = 0; $i -lt 60; $i++) { try { $c = [Net.Sockets.TcpClient]::new('localhost', 5275); $c.Dispose(); Start-Process '%URL%'; break } catch { Start-Sleep -Milliseconds 250 } }"
dotnet run --no-build --project "%PROJECT%" %*
set "EXIT_CODE=%ERRORLEVEL%"

exit /b %EXIT_CODE%
