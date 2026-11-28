@echo off
setlocal EnableExtensions
 title RestaurantOS - Build Installer
cd /d "%~dp0"
call "%~dp0PUBLISH-WINDOWS.bat"
if errorlevel 1 exit /b %ERRORLEVEL%
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" (
 echo Inno Setup 6 was not found.
 echo Install Inno Setup 6, then run this file again.
 pause
 exit /b 2
)
"%ISCC%" "%~dp0Installer\RestaurantOS.iss"
if errorlevel 1 (
 echo Installer compilation failed.
 pause
 exit /b 3
)
echo Installer created in installer-output folder.
pause
