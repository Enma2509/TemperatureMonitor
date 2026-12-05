@echo off
setlocal
set "ROOT=%~dp0.."
dotnet publish "%ROOT%\app\TemperatureMonitor\TemperatureMonitor.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -o "%ROOT%\dist\win-x64"
exit /b %errorlevel%
