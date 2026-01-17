# BMSG Editor Mod - Beat Saber Integration

This project contains two components:

## 1. BeatSaberMod
A Beat Saber mod that adds a button to the main menu to launch the BMSG Editor.

### Features
- Adds "BMSG Editor" button to Beat Saber main menu
- Launches the external editor application
- Built with BSIPA (Beat Saber IPA)

### Installation
1. Build the mod
2. Copy the compiled DLL to your Beat Saber `Plugins` folder
3. Ensure the BMSGEditor executable is in the Beat Saber installation directory

## 2. BMSGEditor
A Windows Forms application for editing Beat Saber maps (BMSG format).

### Features
- Map loading and creation
- Visual beat map editor interface
- Settings configuration
- File management (New, Open, Save)

### Building

**Prerequisites:**
- .NET 6.0 SDK or later
- Visual Studio 2022 (recommended) or VS Code with C# extension

**Build Commands:**
```bash
# Build entire solution
dotnet build

# Build individual projects
dotnet build BeatSaberMod/BeatSaberMod.csproj
dotnet build BMSGEditor/BMSGEditor.csproj

# Publish
dotnet publish BMSGEditor -c Release -o publish
```

### Project Structure
```
BeatSaberMod/
├── Plugin.cs              # Main mod plugin
├── MainMenuController.cs  # Menu button handling
├── manifest.json          # Mod metadata
└── BeatSaberMod.csproj

BMSGEditor/
├── Program.cs             # Entry point
├── EditorForm.cs          # Main editor window
├── EditorForm.Designer.cs # UI components
└── BMSGEditor.csproj
```

### Configuration
- Ensure BMSGEditor.exe is placed alongside or in the Beat Saber installation directory
- The mod will automatically launch the editor when the button is clicked

## Requirements
- Beat Saber (v1.29.1 or compatible)
- BSIPA v4.4.0+
- .NET 6.0+ (for editor)

## Development Notes
- The mod uses BSIPA's scene loading to inject the button
- The editor uses Windows Forms for cross-platform compatibility
- Map data format supports JSON serialization
