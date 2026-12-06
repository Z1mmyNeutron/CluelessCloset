@echo off
rem Double-click this file to start CluelessCloset and open it in your browser.
rem Close this window (or press Ctrl+C) to stop the app.

cd /d "%~dp0"
set URL=http://localhost:5014

where dotnet >nul 2>nul
if errorlevel 1 (
  echo The .NET SDK is not installed. Get it from https://dotnet.microsoft.com/download
  pause
  exit /b 1
)

rem An old copy that is still running locks the build files and makes the build fail.
tasklist /fi "imagename eq CluelessCloset.exe" | find /i "CluelessCloset.exe" >nul
if not errorlevel 1 (
  echo CluelessCloset is already running, which blocks the build.
  choice /m "Stop the running copy and start fresh"
  if errorlevel 2 exit /b 1
  taskkill /im CluelessCloset.exe /f >nul
  timeout /t 1 >nul
)

rem Open the browser as soon as the app answers (checks every second, gives up after 2 minutes).
start "" /b powershell -NoProfile -WindowStyle Hidden -Command ^
  "for ($i = 0; $i -lt 120; $i++) { try { Invoke-WebRequest '%URL%' -UseBasicParsing -TimeoutSec 2 | Out-Null; Start-Process '%URL%'; break } catch { Start-Sleep 1 } }"

echo Starting CluelessCloset at %URL% ...
dotnet run --project src\CluelessCloset --launch-profile http

echo.
echo The app has stopped.
pause
