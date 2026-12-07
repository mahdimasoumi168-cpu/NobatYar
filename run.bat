@echo off
chcp 65001 >nul
cd /d "%~dp0"
if not exist "publish\NobatYar.exe" (echo Run build.bat first.&pause&exit /b 1)
start "" "%~dp0publish\NobatYar.exe"