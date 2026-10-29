@echo off
rem Installs the GMS Revit Addin package this file ships in. See Install.ps1.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
pause
