@echo off
setlocal
cd /d "%~dp0"
echo ============================================
echo RestaurantOS Module 02 and 03 verification
echo ============================================
dotnet --version
if errorlevel 1 goto failed
dotnet restore
if errorlevel 1 goto failed
dotnet build -c Debug
if errorlevel 1 goto failed
echo.
echo BUILD SUCCEEDED. Run the application with: dotnet run
echo Back up your RestaurantOSDesktop database before first launch of this version.
pause
exit /b 0
:failed
echo.
echo VERIFICATION FAILED. Copy the complete error output and share it.
pause
exit /b 1
