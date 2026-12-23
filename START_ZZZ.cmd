@echo off
cd /d "%~dp0"
dotnet run --project "Presenter\Presenter.csproj"
if errorlevel 1 pause
