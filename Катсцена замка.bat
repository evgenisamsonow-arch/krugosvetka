@echo off
chcp 65001 >nul
cd /d "%~dp0Этерия"
start "" "C:\Program Files\Blender Foundation\Blender 5.3\blender.exe" "%CD%\Этерия.blend" --python "%CD%\tools\play.py"
