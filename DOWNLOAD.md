# BMSG Editor Mod - Download & Installation

## Download

### Latest Release: v1.0.0

**Downloads:**
- [BMSG-Editor-v1.0.0.zip](releases/BMSG-Editor-v1.0.0.zip) - Windows/Mac/Linux
- [BMSG-Editor-v1.0.0.tar.gz](releases/BMSG-Editor-v1.0.0.tar.gz) - Unix/Linux

### System Requirements

- **Meta Quest 2** headset
- **Beat Saber** installed on Quest 2
- **Developer Mode** enabled
- **USB connection** to computer
- **ADB** installed (Android SDK Platform Tools)

---

## Installation Guide

### Option 1: Automatic Installation (Easiest)

#### Windows:
1. Download and extract the ZIP file
2. Open the folder
3. **Double-click `install.bat`**
4. Wait for installation to complete

#### Mac/Linux:
1. Download and extract the TAR.GZ file
2. Open Terminal in the extracted folder
3. Run: `chmod +x install.sh && ./install.sh`
4. Wait for installation to complete

### Option 2: Manual Installation (Command Line)

1. Download the APK file
2. Connect Quest 2 via USB
3. Open Command Prompt/Terminal
4. Run:
   ```bash
   adb install com.beatsaber.bmsg.editor.apk
   ```
5. Wait for "Success" message

### Option 3: SideQuest Installation

1. Download and extract the APK
2. Install [SideQuest](https://sidequestvr.com/)
3. Connect Quest 2 via USB
4. Open SideQuest
5. Drag and drop `com.beatsaber.bmsg.editor.apk` into SideQuest
6. Click Install

---

## First Run

1. **Launch Beat Saber** on your Meta Quest 2
2. **Press the Menu button** (Y on right controller, X on left)
3. Look for **"BMSG Editor"** in the pause menu
4. Select it to open the editor

---

## Controls

| Input | Action |
|-------|--------|
| **Right Trigger** | Place note at cursor |
| **Right Grip** | Delete note under cursor |
| **Menu Button (Y/X)** | Open/Close editor UI |
| **Thumbstick** | Navigate menus and select |

---

## Features

✅ **In-VR Editing** - Create maps without removing headset
✅ **Real-time Sync** - Beat-synchronized note placement
✅ **VR Controls** - Full interaction with Touch controllers
✅ **Grid Display** - 4×3 visual grid for precise placement
✅ **Save/Load** - Store maps on Quest 2 storage
✅ **Easy Installation** - One-click installer support

---

## Troubleshooting

### Installation Problems

**"APK won't install"**
- Verify Quest 2 is connected: `adb devices`
- Ensure Developer Mode is enabled
- Try: `adb install -r com.beatsaber.bmsg.editor.apk` (replace existing)

**"adb command not found"**
- Install Android SDK Platform Tools
- Add to PATH or use full path to adb

**"Connection refused"**
- Restart Quest 2
- Reconnect USB cable
- Try different USB port

### Runtime Problems

**"Mod not appearing in menu"**
- Fully restart Beat Saber (not just pause)
- Check installation: `adb shell pm list packages | grep bmsg`
- View errors: `adb logcat | grep BMSG`

**"Controllers not responding"**
- Recalibrate in Quest Settings > Devices > Controllers
- Restart Beat Saber
- Check battery levels

**"Editor won't open"**
- Ensure you're in Beat Saber (not menu)
- Try pressing Menu button again
- Restart the app

---

## File Information

| File | Size | Description |
|------|------|-------------|
| `com.beatsaber.bmsg.editor.apk` | ~15MB | Main mod APK |
| `install.bat` | 2KB | Windows installer |
| `install.sh` | 2KB | Mac/Linux installer |
| `README.md` | 5KB | Documentation |
| `META.json` | 1KB | Package metadata |

---

## Uninstallation

To remove the mod:

```bash
adb uninstall com.beatsaber.bmsg.editor
```

Or through Quest 2 Settings:
1. Settings > Apps & Games
2. Find "BMSG Editor"
3. Select > Uninstall

---

## Support & Updates

- **Version:** 1.0.0
- **Release Date:** January 17, 2026
- **Platform:** Meta Quest 2
- **Game:** Beat Saber v1.29.1+

For bug reports or feature requests, visit the GitHub repository.

---

## License

BMSG Editor Mod - Beat Saber Modding Community

---

## Quick Links

- [GitHub Repository](https://github.com/maysonplaysvr-rgb/Remade)
- [Beat Saber Modding Community](https://discord.gg/beatsabermods)
- [SideQuest](https://sidequestvr.com/)
- [Android SDK Tools](https://developer.android.com/studio/command-line/adb)
