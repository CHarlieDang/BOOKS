@echo off
chcp 65001 >nul
set PYTHONIOENCODING=utf-8
title Moc thu - ke sach
cd /d "%~dp0"
rem Cap nhat danh muc truoc khi mo (bo qua neu may chua co Python/thu vien)
python -c "import openpyxl, pypdf" 2>nul && (echo Dang cap nhat danh muc... & python build_catalog.py & echo.)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0serve.ps1"
if errorlevel 1 pause
