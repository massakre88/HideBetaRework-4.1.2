@echo off
setlocal

echo ============================================
echo   A compilar HideBetaRework (Release)...
echo ============================================

dotnet build HideBetaRework.csproj -c Release

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ============================================
    echo   ERRO NA COMPILACAO. Ve as mensagens acima.
    echo   Verifica o caminho SptRoot no .csproj.
    echo ============================================
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo ============================================
echo   Compilado com sucesso!
echo   DLL em: bin\Release\HideBetaRework.dll
echo   (ja copiada para BepInEx\plugins, se o
echo    caminho SptRoot estiver correto)
echo ============================================
pause
