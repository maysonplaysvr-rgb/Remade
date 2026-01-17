using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace BMSGEditorMAUI
{
    public class EditorViewModel
    {
        public List<string> NoteTypes { get; } = new() { "Red", "Blue" };
        public List<string> CutDirections { get; } = new() 
        { 
            "Up", "Down", "Left", "Right", 
            "Up-Left", "Up-Right", "Down-Left", "Down-Right", "Any" 
        };

        public string SelectedNoteType { get; set; } = "Red";
        public string SelectedDirection { get; set; } = "Up";
        public string CurrentTime { get; set; } = "0.0";
        public string Status { get; set; } = "Ready";

        public BeatMap CurrentMap { get; set; } = BeatMap.CreateNew();
        public List<(string Name, string Notes, string Modified)> MapFiles { get; set; } = new();

        // Settings
        public string BeatSaberPath { get; set; } = "";
        public bool AutoSave { get; set; } = true;
        public bool ShowGrid { get; set; } = true;
        public bool SoundPreview { get; set; } = false;

        public void SaveMap(string filePath)
        {
            try
            {
                string json = CurrentMap.ToJson();
                File.WriteAllText(filePath, json);
                Status = $"Map saved: {Path.GetFileName(filePath)}";
            }
            catch (Exception ex)
            {
                Status = $"Save failed: {ex.Message}";
            }
        }

        public void LoadMap(string filePath)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                CurrentMap = BeatMap.FromJson(json);
                Status = $"Loaded: {Path.GetFileName(filePath)} ({CurrentMap.Notes.Count} notes)";
            }
            catch (Exception ex)
            {
                Status = $"Load failed: {ex.Message}";
            }
        }

        public void PlaceNote(float time, int lineIndex, int lineLayer)
        {
            if (float.TryParse(CurrentTime, out float noteTime))
            {
                int noteType = NoteTypes.IndexOf(SelectedNoteType);
                int cutDir = CutDirections.IndexOf(SelectedDirection);
                
                Note newNote = new Note(noteTime, lineIndex, lineLayer, noteType, cutDir);
                CurrentMap.Notes.Add(newNote);
                Status = $"Note placed - Total: {CurrentMap.Notes.Count}";
            }
        }
    }
}
