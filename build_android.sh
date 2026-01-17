#!/bin/bash
# Build script for BMSG Editor - Android Only

echo "Building BMSG Editor for Android..."
dotnet build BMSGEditorMAUI/BMSGEditorMAUI.csproj -f net8.0-android -c Release

echo ""
echo "Build complete!"
echo "APK location: BMSGEditorMAUI/bin/Release/net8.0-android/com.bmsg.editor-Signed.apk"
echo ""
echo "To install on Quest:"
echo "adb install BMSGEditorMAUI/bin/Release/net8.0-android/com.bmsg.editor-Signed.apk"
