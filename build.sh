#!/bin/bash
# Build script for BMSG Editor Mod

echo "Building BMSG Editor Mod..."
dotnet build BeatSaberMod/BeatSaberMod.csproj -c Release

echo "Building BMSG Editor..."
dotnet build BMSGEditor/BMSGEditor.csproj -c Release

echo "Building Mod Installer..."
dotnet build ModInstaller/ModInstaller.csproj -c Release

echo ""
echo "Build complete! Output files:"
echo "- BeatSaberMod/bin/Release/net4.7.2/BeatSaberMod.dll"
echo "- BMSGEditor/bin/Release/net6.0-windows/BMSGEditor.exe"
echo "- ModInstaller/bin/Release/net6.0-windows/ModInstaller.exe"
