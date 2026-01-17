#!/bin/bash
# Build script for Beat Saber Quest 2 BMSG Editor Mod

echo "Building BMSG Editor Mod for Meta Quest 2..."
dotnet build BeatSaberModQuest2/BeatSaberModQuest2.csproj -f net6.0-android -c Release

echo ""
echo "Build complete!"
echo ""
echo "APK location: BeatSaberModQuest2/bin/Release/net6.0-android/com.beatsaber.bmsg.editor.apk"
echo ""
echo "To install on Quest 2:"
echo "  1. Connect Quest 2 via USB"
echo "  2. Enable Developer Mode"
echo "  3. Run: adb install BeatSaberModQuest2/bin/Release/net6.0-android/com.beatsaber.bmsg.editor.apk"
echo ""
echo "Or use SideQuest:"
echo "  1. Open SideQuest"
echo "  2. Drag and drop the APK file"
