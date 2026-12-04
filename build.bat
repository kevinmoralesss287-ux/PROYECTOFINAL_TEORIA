@echo off
setlocal
cd /d "%~dp0"
dotnet build SimuladorAutomataPila.csproj -c Release
exit /b %ERRORLEVEL%
