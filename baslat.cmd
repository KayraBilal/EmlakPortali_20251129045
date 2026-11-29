@echo off
chcp 65001 >nul
title Emlak Portali - 20251129045 (ASP.NET Core MVC + SQL Server)
echo ====================================================================
echo   EMLAK PORTALI YONETIM SISTEMI BASLATILIYOR (Ogrenci No: 20251129045)
echo ====================================================================
echo.

set "PATH=%PATH%;C:\Program Files\dotnet;C:\Program Files\Microsoft SQL Server\150\Tools\Binn"

if exist "C:\Program Files\Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe" (
    "C:\Program Files\Microsoft SQL Server\150\Tools\Binn\SqlLocalDB.exe" start MSSQLLocalDB >nul 2>&1
)

cd /d "%~dp0EmlakPortali"
start "" "http://localhost:5145"
dotnet run --urls "http://localhost:5145"
pause
