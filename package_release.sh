#!/bin/bash
# Package and prepare BMSG Editor Mod for download

echo "==================================="
echo "BMSG Editor Mod - Build & Package"
echo "==================================="
echo ""

# Build APK
echo "Building APK..."
dotnet build BeatSaberModQuest2/BeatSaberModQuest2.csproj -f net6.0-android -c Release

if [ $? -ne 0 ]; then
    echo "Build failed!"
    exit 1
fi

# Create release directory
mkdir -p releases
mkdir -p releases/BMSG-Editor-v1.0.0

# Copy APK
APK_SOURCE="BeatSaberModQuest2/bin/Release/net6.0-android/com.beatsaber.bmsg.editor.apk"
if [ -f "$APK_SOURCE" ]; then
    cp "$APK_SOURCE" "releases/BMSG-Editor-v1.0.0/"
    echo "✓ APK copied to releases"
else
    echo "APK not found at $APK_SOURCE"
    exit 1
fi

# Create README for download
cat > "releases/BMSG-Editor-v1.0.0/README.md" << 'EOF'
# BMSG Editor Mod for Beat Saber Quest 2

## Quick Start

1. **Connect Quest 2 to your computer via USB**
2. **Enable Developer Mode** on your Quest
3. **Run the installer**:
   ```bash
   adb install com.beatsaber.bmsg.editor.apk
   ```
4. **Launch Beat Saber** on Quest 2
5. **Press Menu button** → Select "BMSG Editor"

## Features

- ✅ In-VR map editing with Touch controllers
- ✅ Real-time beat synchronization
- ✅ Visual 4×3 grid for note placement
- ✅ Save/Load maps to Quest storage
- ✅ Trigger: Place notes | Grip: Delete notes

## Controls

| Button | Action |
|--------|--------|
| **Trigger** | Place note at cursor |
| **Grip** | Delete note under cursor |
| **Menu (Y/X)** | Open/Close editor menu |
| **Thumbstick** | Navigate and select |

## Requirements

- Meta Quest 2 headset
- Beat Saber installed on Quest 2
- Developer Mode enabled
- ADB installed on computer (Android SDK Platform Tools)

## Troubleshooting

**"APK won't install"**
- Verify USB connection
- Check Developer Mode is enabled
- Ensure Quest 2 is recognized: `adb devices`

**"Mod not appearing in Beat Saber"**
- Restart Beat Saber completely
- Check that mod installed successfully
- View logs: `adb logcat | grep BMSG`

**"Controllers not responding"**
- Recalibrate controllers in Quest Settings
- Restart Beat Saber
- Check controller battery levels

## Version

BMSG Editor v1.0.0 for Beat Saber

## Support

For issues or questions, check the documentation or Beat Saber modding community forums.
EOF

# Create installation script for Windows
cat > "releases/BMSG-Editor-v1.0.0/install.bat" << 'EOF'
@echo off
echo.
echo BMSG Editor Mod Installer for Beat Saber Quest 2
echo ================================================
echo.
echo Make sure your Meta Quest 2 is connected via USB and Developer Mode is enabled.
echo.
pause

adb install com.beatsaber.bmsg.editor.apk

if %errorlevel% equ 0 (
    echo.
    echo ✓ Installation successful!
    echo.
    echo Next steps:
    echo 1. Restart Beat Saber on your Quest 2
    echo 2. Press the Menu button
    echo 3. Select "BMSG Editor"
    echo.
) else (
    echo.
    echo ✗ Installation failed!
    echo.
    echo Make sure:
    echo - Quest 2 is connected via USB
    echo - Developer Mode is enabled
    echo - ADB is installed (Android SDK Platform Tools)
    echo.
)

pause
EOF

# Create installation script for Mac/Linux
cat > "releases/BMSG-Editor-v1.0.0/install.sh" << 'EOF'
#!/bin/bash
echo ""
echo "BMSG Editor Mod Installer for Beat Saber Quest 2"
echo "================================================"
echo ""
echo "Make sure your Meta Quest 2 is connected via USB and Developer Mode is enabled."
echo ""
read -p "Press Enter to continue..."

adb install com.beatsaber.bmsg.editor.apk

if [ $? -eq 0 ]; then
    echo ""
    echo "✓ Installation successful!"
    echo ""
    echo "Next steps:"
    echo "1. Restart Beat Saber on your Quest 2"
    echo "2. Press the Menu button"
    echo "3. Select 'BMSG Editor'"
    echo ""
else
    echo ""
    echo "✗ Installation failed!"
    echo ""
    echo "Make sure:"
    echo "- Quest 2 is connected via USB"
    echo "- Developer Mode is enabled"
    echo "- ADB is installed (Android SDK Platform Tools)"
    echo ""
fi
EOF

chmod +x "releases/BMSG-Editor-v1.0.0/install.sh"

# Create metadata file
cat > "releases/BMSG-Editor-v1.0.0/META.json" << 'EOF'
{
  "name": "BMSG Editor Mod",
  "version": "1.0.0",
  "author": "BMSG Development",
  "description": "In-VR Beat Saber map editor for Quest 2",
  "platform": "Meta Quest 2",
  "gameName": "Beat Saber",
  "gameVersion": "1.29.1+",
  "downloadUrl": "https://github.com/maysonplaysvr-rgb/Remade/releases",
  "releaseDate": "2026-01-17",
  "features": [
    "In-VR Map Editor",
    "VR Controller Support",
    "Real-time Beat Sync",
    "Save/Load Maps",
    "Visual Grid"
  ],
  "controls": {
    "trigger": "Place note",
    "grip": "Delete note",
    "menu": "Toggle editor",
    "thumbstick": "Navigate"
  }
}
EOF

# Create package info
cat > "releases/BMSG-Editor-v1.0.0/PACKAGE.txt" << 'EOF'
BMSG Editor Mod v1.0.0
======================

Package Contents:
- com.beatsaber.bmsg.editor.apk (Main mod APK)
- install.bat (Windows installation script)
- install.sh (Mac/Linux installation script)
- README.md (Full documentation)
- META.json (Package metadata)

Installation Methods:

1. AUTOMATIC (Easiest)
   Windows: Double-click install.bat
   Mac/Linux: Run ./install.sh

2. MANUAL (Command Line)
   adb install com.beatsaber.bmsg.editor.apk

3. SIDEQUEST
   Drag and drop APK into SideQuest

File: com.beatsaber.bmsg.editor.apk
Size: ~15MB
Format: Android APK
Target: Meta Quest 2
Game: Beat Saber

For more information, see README.md
EOF

# Create compressed archive
cd releases
tar -czf "BMSG-Editor-v1.0.0.tar.gz" "BMSG-Editor-v1.0.0/"
zip -r "BMSG-Editor-v1.0.0.zip" "BMSG-Editor-v1.0.0/" -q

echo ""
echo "==================================="
echo "✓ Package Ready for Download"
echo "==================================="
echo ""
echo "Location: releases/"
echo ""
echo "Available downloads:"
echo "  - BMSG-Editor-v1.0.0/ (Uncompressed folder)"
echo "  - BMSG-Editor-v1.0.0.tar.gz (Unix/Mac)"
echo "  - BMSG-Editor-v1.0.0.zip (Windows)"
echo ""
echo "To install:"
echo "  1. Download the package"
echo "  2. Run: adb install com.beatsaber.bmsg.editor.apk"
echo "  3. Or run: install.bat (Windows) / install.sh (Mac/Linux)"
echo ""
