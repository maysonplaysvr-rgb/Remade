# Installation Instructions

## Automatic Installation (Recommended)

1. Run `ModInstaller.exe`
2. Click "Auto-Detect" to find your Beat Saber installation
3. Set the install location for the editor
4. Click "Install"
5. Done! The mod will be active the next time you open Beat Saber

## Manual Installation

### For the Mod (Plugin):
1. Build or download `BeatSaberMod.dll`
2. Navigate to your Beat Saber installation folder
3. Go to `Plugins` folder (create if it doesn't exist)
4. Copy `BeatSaberMod.dll` into the `Plugins` folder
5. Restart Beat Saber

**Expected result:** A "BMSG Editor" button will appear in the main menu

### For the Editor Application:
1. Build or download `BMSGEditor.exe`
2. Place it in any convenient location (Desktop, Program Files, etc.)
3. You can create a shortcut to it
4. The mod will automatically find and launch it when you click the button

## Verification

When you open Beat Saber:
1. You should see a new "BMSG Editor" button in the main menu (between other menu buttons)
2. Clicking it will launch the BMSGEditor application
3. You can create and edit beat maps in the editor
4. Use the Playtest feature to test your maps

## Requirements

- Beat Saber (v1.29.1 or compatible)
- BSIPA mod loader installed
- .NET 6.0+ runtime (for the editor - included in installer)

## Troubleshooting

**Mod not appearing in menu:**
- Check that `BeatSaberMod.dll` is in the `Plugins` folder
- Make sure BSIPA is installed
- Check Beat Saber's console for error messages

**Editor won't launch:**
- Verify `BMSGEditor.exe` location is correct
- Check that you have .NET 6.0+ installed
- Run the installer to auto-configure paths

**Button not visible:**
- Restart Beat Saber completely
- Check the log files in the Beat Saber folder
