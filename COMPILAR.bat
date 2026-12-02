@echo off
setlocal
cd /d "%~dp0"
dotnet build SelectionSort_WinForms.sln -c Release
exit /b %errorlevel%
