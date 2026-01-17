# BMSG Editor Mod - Meta Quest 2 VR

An in-game Beat Saber mod for **Meta Quest 2** that lets you create and edit beat maps directly in VR.

## Overview

The BMSG Editor Mod integrates seamlessly into Beat Saber on Quest 2, enabling map creation and editing using VR controllers without leaving the game.

## Features

✅ **In-VR Map Editor** - Edit maps while wearing the headset
✅ **VR Controller Support** - Use Quest 2 Touch controllers for all interactions
✅ **Real-time Preview** - Instantly see changes as you make them
✅ **Touch-Optimized UI** - Intuitive VR interface for 3D interaction
✅ **Save/Load** - Store maps on Quest 2 internal storage
✅ **Gesture Controls** - Swipe, grab, and point gestures
✅ **Performance Optimized** - Runs smoothly on Quest 2 hardware

## Installation

### Method 1: SideQuest (Recommended)
1. Install [SideQuest](https://sidequestvr.com/) on your computer
2. Connect Meta Quest 2 via USB
3. Download BeatSaberModQuest2.apk
4. Drag and drop into SideQuest
5. Open Beat Saber and find "BMSG Editor" in the pause menu

### Method 2: ADB Command Line
```bash
adb install BeatSaberModQuest2.apk
```

### Method 3: Manual APK Installation
1. Connect Quest 2 to computer via USB
2. Enable Developer Mode in Quest Settings
3. Copy APK to Quest 2 using ADB or file manager
4. Install using quest app manager

## Controls

| Action | Input |
|--------|-------|
| **Place Note** | Trigger button |
| **Delete Note** | Grip button |
| **Open Menu** | Menu button (Y/X) |
| **Navigate** | Thumbstick |
| **Select** | Click thumbstick |
| **Rotate View** | Pull trigger + rotate controller |

## Usage

1. Launch Beat Saber on Quest 2
2. Press the Menu button (Y on right controller, X on left)
3. Select "BMSG Editor" from the pause menu
4. Use controllers to:
   - **Point and Trigger** to place notes
   - **Point and Grip** to delete notes
   - **Menu button** to open editor controls
   - **Thumbstick** to navigate menus and select options

## Map Format

Maps are stored as JSON files:

```json
{
  "version": "2.0.0",
  "songName": "My Map",
  "songArtist": "Artist",
  "bpm": 120,
  "notes": [
    {
      "time": 1.5,
      "lineIndex": 2,
      "lineLayer": 1,
      "type": 0,
      "cutDirection": 0
    }
  ]
}
```

## Technical Details

- **Platform**: Meta Quest 2 (Android ARM64)
- **Engine**: Built for Beat Saber VR framework
- **Input**: OpenXR controller support
- **Storage**: /sdcard/BMSG/
- **Performance**: Optimized for 90 FPS VR

## Requirements

- Meta Quest 2 headset
- Beat Saber installed (latest version)
- Developer Mode enabled on Quest
- Minimum 1GB free storage

## Building from Source

```bash
# Build Quest 2 APK
dotnet build BeatSaberModQuest2/BeatSaberModQuest2.csproj -f net6.0-android -c Release

# Output location
# BeatSaberModQuest2/bin/Release/net6.0-android/com.beatsaber.bmsg.editor.apk
```

## Project Structure

```
BeatSaberModQuest2/
├── BeatSaberEditorMod.cs    # Main mod entry point
├── VRController.cs           # Quest 2 controller input handling
├── EditorUI.cs              # In-VR user interface
├── MapData.cs               # Beat map data model
└── README.md
```

## Troubleshooting

### Mod won't appear in menu
- Restart Beat Saber completely
- Ensure Developer Mode is enabled
- Check that APK installed successfully with `adb shell pm list packages | grep bmsg`

### Controllers not responding
- Recalibrate controllers in Quest Settings
- Restart Beat Saber
- Check controller batteries

### Performance issues
- Close other background apps on Quest
- Reduce map complexity
- Ensure sufficient storage space (minimum 500MB free)

### Can't save maps
- Check storage permissions in Quest App Library
- Verify at least 100MB free storage
- Ensure `/sdcard/BMSG/` directory exists

## Future Updates

- Audio waveform visualization
- Real-time map difficulty rating
- Multiple difficulty levels
- Cloud sync support
- Custom UI themes

## Support

For issues or feature requests, check the Beat Saber modding community forums or GitHub issues.

