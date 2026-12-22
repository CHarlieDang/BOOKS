@echo off
chcp 65001 >nul
set PYTHONIOENCODING=utf-8
title Cap nhat danh muc sach
cd /d "%~dp0"
where python >nul 2>nul || (echo Chua co Python tren may. Cai tai https://www.python.org/downloads/ roi chay lai. & pause & exit /b 1)
python -c "import openpyxl, pypdf" 2>nul || (echo Lan dau: dang cai thu vien openpyxl va pypdf, can mang internet... & python -m pip install --user -q openpyxl pypdf || (echo Khong cai duoc thu vien. Kiem tra mang roi chay lai. & pause & exit /b 1))
echo Dang quet ke sach...
python app\scripts\build_catalog.py
echo.
pause
