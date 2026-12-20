@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
set "cli=%LOCALAPPDATA%\Unity\bin\unity.exe"
if not exist "%cli%" set "cli=unity"
echo Подтвердите вход в открывшемся браузере. Оставьте это окно открытым.
"%cli%" auth login
if errorlevel 1 goto done
"%cli%" license status --non-interactive
echo Если лицензия уже активна, нажмите N.
echo Условия Unity Personal доступны на https://unity.com/legal/editor-terms-of-service/software
echo Нажимая Y, вы подтверждаете право на Unity Personal и принимаете условия лицензии Unity Personal.
choice /C YN /N /M "Активировать Personal и принять условия? [Y/N] "
if not "%errorlevel%"=="1" goto done
"%cli%" license activate --personal --accept-eula
:done
"%cli%" license status --non-interactive
pause
