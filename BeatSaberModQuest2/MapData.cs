using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BeatSaberModQuest2
{
    /// <summary>
    /// Represents a single note in the beat map
    /// </summary>
    public class Note
    {
        [JsonProperty("time")]
        public float Time { get; set; }

        [JsonProperty("lineIndex")]
        public int LineIndex { get; set; }

        [JsonProperty("lineLayer")]
        public int LineLayer { get; set; }

        [JsonProperty("type")]
        public int Type { get; set; } // 0: Red, 1: Blue

        [JsonProperty("cutDirection")]
        public int CutDirection { get; set; }

        public Note() { }

        public Note(float time, int lineIndex, int lineLayer, int type, int cutDirection)
        {
            Time = time;
            LineIndex = lineIndex;
            LineLayer = lineLayer;
            Type = type;
            CutDirection = cutDirection;
        }
    }

    /// <summary>
    /// Represents a complete beat map
    /// </summary>
    public class MapData
    {
        [JsonProperty("version")]
        public string Version { get; set; } = "2.0.0";

        [JsonProperty("songName")]
        public string SongName { get; set; } = "Untitled";

        [JsonProperty("songArtist")]
        public string SongArtist { get; set; } = "Unknown";

        [JsonProperty("audioPath")]
        public string AudioPath { get; set; } = "";

        [JsonProperty("bpm")]
        public float BPM { get; set; } = 120f;

        [JsonProperty("offset")]
        public float Offset { get; set; } = 0f;

        [JsonProperty("difficulty")]
        public string Difficulty { get; set; } = "Normal";

        [JsonProperty("notes")]
        public List<Note> Notes { get; set; } = new List<Note>();

        /// <summary>
        /// Create a new empty map
        /// </summary>
        public static MapData CreateNew()
        {
            return new MapData();
        }

        /// <summary>
        /// Serialize map to JSON
        /// </summary>
        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        /// <summary>
        /// Deserialize map from JSON
        /// </summary>
        public static MapData FromJson(string json)
        {
            return JsonConvert.DeserializeObject<MapData>(json) ?? new MapData();
        }

        /// <summary>
        /// Get map statistics
        /// </summary>
        public (int redNotes, int blueNotes, float duration) GetStats()
        {
            int red = 0, blue = 0;
            float maxTime = 0;

            foreach (var note in Notes)
            {
                if (note.Type == 0) red++;
                else if (note.Type == 1) blue++;
                maxTime = Math.Max(maxTime, note.Time);
            }

            return (red, blue, maxTime);
        }
    }
}
