@echo off
rem Bien dich TangThuCac.exe (dung csc.exe co san trong Windows) vao thu muc catalog
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /win32icon:bagua.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:..\..\TangThuCac.exe TangThuCac.cs
if errorlevel 1 exit /b 1
echo Da tao catalog\TangThuCac.exe
