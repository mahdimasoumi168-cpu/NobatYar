@echo off
setlocal
chcp 65001 >nul
title NobatYar Windows Batch Build
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
 echo .NET 8 SDK is required only to BUILD this application.
 echo Download: https://dotnet.microsoft.com/download/dotnet/8.0
 pause
 exit /b 1
)
dotnet restore NobatYar.csproj
if errorlevel 1 goto failed
dotnet publish NobatYar.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
if errorlevel 1 goto failed
echo BUILD SUCCESS: publish\NobatYar.exe
pause
exit /b 0
:failed
echo BUILD FAILED
pause
exit /b 1