@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" "src\Stroy.csproj" /p:Configuration=Release /nologo
if errorlevel 1 exit /b 1
echo src\bin\Release\Stroy.exe
