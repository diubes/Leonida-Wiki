@echo off
setlocal
cd /d "%~dp0"
title Leonida - owner setup
if /I "%~1"=="--check" set "CheckLaunch=true"
if exist "Leonida.exe" goto portable
if exist "..\work\sdk\dotnet.exe" set "PATH=%CD%\..\work\sdk;%PATH%"
if exist "..\..\work\sdk\dotnet.exe" set "PATH=%CD%\..\..\work\sdk;%PATH%"
if not defined LeonidaData if exist "..\Leonida-Windows\App_Data\leonida.db" set "LeonidaData=%CD%\..\Leonida-Windows\App_Data"
dotnet run --project WebApplication2.csproj --no-launch-profile -- --OpenBrowser true --SetupOwner true
goto done
:portable
Leonida.exe --OpenBrowser true --SetupOwner true
:done
if errorlevel 1 (
  if not defined CheckLaunch pause
  exit /b 1
)
exit /b 0
