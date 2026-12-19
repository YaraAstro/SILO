@echo off
setlocal
cd /d "%~dp0"
set "proof=Phase0\bin\Release\net10.0-windows\Phase0.exe"
if not exist "%proof%" (
    dotnet build Phase0 -c Release || (pause & exit /b 1)
)
start "" "%proof%" --demo-parent
