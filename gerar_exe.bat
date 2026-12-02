@echo off
echo ==========================================
echo   Gerando executavel independente Termo.exe
echo ==========================================
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./ExecutavelPronto
if %errorlevel% equ 0 (
    echo.
    echo [SUCESSO] Executavel gerado em: ExecutavelPronto\Termo.exe
) else (
    echo.
    echo [ERRO] Falha ao gerar o executavel. Verifique se o .NET 8 SDK esta instalado.
)
pause
