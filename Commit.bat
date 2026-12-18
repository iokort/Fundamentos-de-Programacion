@echo off
setlocal
cd /d "%~dp0"
git status --short || goto error
git add -- Logica Vistas Main.cs Main.Designer.cs Fundamentos.csproj README.md Commit.bat || goto error
git diff --cached --stat
choice /M "Crear commit con estos cambios"
if errorlevel 2 goto fin
git commit || goto error
choice /M "Enviar commit a origin"
if errorlevel 2 goto fin
git push || goto error
goto fin
:error
echo Error de Git. Revisa el mensaje anterior.
:fin
pause
