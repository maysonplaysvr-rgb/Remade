using Newtonsoft.Json;
using System.Collections.Generic;

namespace BMSGEditor
{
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

        public Note()
        {
        }

        public Note(float time, int lineIndex, int lineLayer, int type, int cutDirection)
        {
            Time = time;
            LineIndex = lineIndex;
            LineLayer = lineLayer;
            Type = type;
            CutDirection = cutDirection;
        }
    }

    public class BeatMap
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

        public static BeatMap CreateNew()
        {
            return new BeatMap();
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        public static BeatMap FromJson(string json)
        {
            return JsonConvert.DeserializeObject<BeatMap>(json) ?? new BeatMap();
        }
    }
}
