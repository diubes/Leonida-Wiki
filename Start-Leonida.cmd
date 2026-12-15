@echo off
setlocal
cd /d "%~dp0"
title Leonida Wiki - http://127.0.0.1:5186
echo Open http://127.0.0.1:5186 in your browser when the server is ready.
echo Press Ctrl+C to stop the server.
if exist "Leonida.exe" goto portable
if exist "..\work\sdk\dotnet.exe" set "PATH=%CD%\..\work\sdk;%PATH%"
if exist "..\Leonida-Windows\App_Data\leonida.db" set "LeonidaData=%CD%\..\Leonida-Windows\App_Data"
if exist "obj\project.assets.json" goto cached
dotnet run --project WebApplication2.csproj --no-launch-profile
goto done
:cached
dotnet run --project WebApplication2.csproj --no-launch-profile --no-restore
goto done
:portable
Leonida.exe
:done
if errorlevel 1 pause
