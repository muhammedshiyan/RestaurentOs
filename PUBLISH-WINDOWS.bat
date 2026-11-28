@echo off
setlocal EnableExtensions
 title RestaurantOS - Windows Publish
 color 0B
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo .NET 10 SDK is required.& pause& exit /b 1)
where sqllocaldb >nul 2>&1 || (echo SQL Server Express LocalDB is required on the target computer.& echo Install LocalDB before using the published app.& pause& exit /b 2)
echo Publishing self-contained Windows x64 application...
dotnet restore .\RestaurantOS.csproj
if errorlevel 1 goto :failed
dotnet publish .\RestaurantOS.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o .\publish
if errorlevel 1 goto :failed
echo.
echo Publish complete: %CD%\publish\RestaurantOS.exe
echo Copy the entire publish folder to the target PC. SQL Server LocalDB is a separate prerequisite.
pause
exit /b 0
:failed
echo Publish failed. Review the build errors above.
pause
exit /b 1
