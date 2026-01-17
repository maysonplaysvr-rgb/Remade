@echo off
REM Package BMSG Editor Mod for download (Windows)

echo.
echo ===================================
echo BMSG Editor Mod - Build ^& Package
echo ===================================
echo.

echo Building APK...
dotnet build BeatSaberModQuest2\BeatSaberModQuest2.csproj -f net6.0-android -c Release

if %errorlevel% neq 0 (
    echo Build failed!
    pause
    exit /b 1
)

REM Create release directory
if not exist "releases" mkdir releases
if not exist "releases\BMSG-Editor-v1.0.0" mkdir releases\BMSG-Editor-v1.0.0

REM Copy APK
set APK_SOURCE=BeatSaberModQuest2\bin\Release\net6.0-android\com.beatsaber.bmsg.editor.apk
if exist "%APK_SOURCE%" (
    copy "%APK_SOURCE%" "releases\BMSG-Editor-v1.0.0\"
    echo. ^✓ APK copied to releases
) else (
    echo APK not found at %APK_SOURCE%
    pause
    exit /b 1
)

REM Copy installation script
copy "releases\BMSG-Editor-v1.0.0\install.bat" "releases\BMSG-Editor-v1.0.0\" >nul

echo.
echo ===================================
echo. ^✓ Package Ready for Download
echo ===================================
echo.
echo Location: releases\BMSG-Editor-v1.0.0\
echo.
echo Contents:
echo   - com.beatsaber.bmsg.editor.apk
echo   - install.bat (Double-click to install)
echo   - README.md (Instructions)
echo   - META.json (Metadata)
echo.
echo To share or upload:
echo   Zip the folder: releases\BMSG-Editor-v1.0.0\
echo.
pause
