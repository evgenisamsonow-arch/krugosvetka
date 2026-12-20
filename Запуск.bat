@echo off
cd /d "%~dp0"
where pyw >nul 2>&1 && start "" pyw -3 "%~dp0main.py" && exit /b
where py >nul 2>&1 && start "" py -3 "%~dp0main.py" && exit /b
start "" python "%~dp0main.py"
