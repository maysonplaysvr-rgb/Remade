# Beat Saber Quest 2 - BMSG Editor Mod

A VR-native in-game Beat Saber map editor mod exclusively for Meta Quest 2.

## Overview

This mod integrates directly into Beat Saber on Quest 2, allowing you to create and edit beat maps inside VR using the Quest 2 controllers.

## Features

- **In-VR Map Editor** - Edit maps while wearing the headset
- **VR Controller Support** - Use Quest 2 Touch controllers for note placement
- **Real-time Preview** - See your map changes instantly
- **Touch Menu** - Intuitive UI designed for VR
- **Save/Load** - Store maps on Quest 2 storage
- **Gesture Controls** - Swipe and grab gestures for editing

## Requirements

- Meta Quest 2 headset
- Beat Saber installed on Quest 2
- Sidequest or ADB for mod installation
- Developer Mode enabled

## Installation

### Via SideQuest (Easiest)
1. Install SideQuest on your computer
2. Connect Quest 2 via USB
3. Download BeatSaberModQuest2.apk
4. Drag and drop into SideQuest
5. Launch Beat Saber and find "Map Editor" in pause menu

### Via ADB
```bash
adb install BeatSaberModQuest2.apk
```

## Usage

1. Start Beat Saber on Quest 2
2. During gameplay or from menu, press the Menu button
3. Select "Open BMSG Editor"
4. Use controllers to:
   - **Trigger** - Place notes
   - **Grip** - Delete notes
   - **Thumbstick** - Navigate menu
   - **Y/X buttons** - Change options

## Project Structure

```
BeatSaberModQuest2/
├── Plugins/
│   ├── BeatSaberEditorMod.cs     # Main mod entry point
│   ├── VRController.cs            # VR input handling
│   ├── EditorUI.cs                # In-VR UI system
│   └── MapData.cs                 # Map model
├── Resources/
│   ├── Shaders/
│   ├── Models/
│   └── UI/
└── BeatSaberModQuest2.csproj
```

## Building

```bash
# Build Quest 2 APK
dotnet build BeatSaberModQuest2/BeatSaberModQuest2.csproj -f net6.0-android -c Release
```

## Development

- Built for Quest 2 (Android ARM64)
- Uses Beat Saber's VR framework
- Supports OpenXR for controller input
- Optimized for VR performance

## Troubleshooting

- **Mod not appearing** - Restart Beat Saber, check Developer Mode is enabled
- **Controllers not responding** - Recalibrate controllers in Quest settings
- **Performance issues** - Reduce map complexity, ensure sufficient Quest storage
