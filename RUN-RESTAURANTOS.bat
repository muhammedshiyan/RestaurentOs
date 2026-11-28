@echo off
setlocal EnableExtensions
 title RestaurantOS - Monolithic Desktop
 color 0B
set "ROOT=%~dp0"
cd /d "%ROOT%"
echo.
echo ============================================================
echo       RESTAURANTOS - SINGLE DESKTOP APPLICATION
echo ============================================================
echo.
where dotnet >nul 2>&1
if errorlevel 1 (
 echo ERROR: .NET 10 SDK is not installed.
 echo Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0
 goto :failed
)
for /f "tokens=1" %%v in ('dotnet --version') do set "SDK=%%v"
echo Detected .NET SDK: %SDK%
if not exist "%ROOT%RestaurantOS.csproj" (
 echo ERROR: RestaurantOS.csproj was not found. Run this file from the extracted project folder.
 goto :failed
)
where sqllocaldb >nul 2>&1
if errorlevel 1 (
 echo ERROR: SQL Server LocalDB is not installed.
 echo Install SQL Server Express LocalDB, then run this file again.
 echo The application uses LocalDB for its local database; no separate API is required.
 goto :failed
)
sqllocaldb info MSSQLLocalDB >nul 2>&1
if errorlevel 1 (
 echo Creating SQL Server LocalDB instance...
 sqllocaldb create MSSQLLocalDB
)
sqllocaldb start MSSQLLocalDB >nul 2>&1

echo.
echo [1/2] Restoring NuGet packages...
dotnet restore "%ROOT%RestaurantOS.csproj"
if errorlevel 1 goto :failed

echo.
echo [2/2] Building and launching RestaurantOS...
dotnet run --project "%ROOT%RestaurantOS.csproj" -c Release
set "APP_EXIT=%ERRORLEVEL%"
echo.
echo RestaurantOS has closed. Exit code: %APP_EXIT%
echo Press any key to close this launcher.
pause >nul
exit /b %APP_EXIT%

:failed
echo.
echo Startup could not continue. Review the message above.
echo Press any key to close this launcher.
pause >nul
exit /b 1
