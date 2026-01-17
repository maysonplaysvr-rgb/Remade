// Android-specific Beat Saber mod detection and support
using System;
using System.IO;

namespace BMSGEditorMAUI
{
    public class AndroidModSupport
    {
        public static string GetQuestBeatSaberPath()
        {
            // Quest stores mods and beat saber data in
            // /data/data/com.beatgames.beatsaber/
            // /sdcard/Android/data/com.beatgames.beatsaber/

            string[] possiblePaths = new[]
            {
                "/sdcard/Android/data/com.beatgames.beatsaber/",
                "/data/data/com.beatgames.beatsaber/",
                Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "/BeatSaber/"
            };

            foreach (var path in possiblePaths)
            {
                if (Directory.Exists(path))
                    return path;
            }

            return null;
        }

        public static string GetCustomSongsPath()
        {
            string basePath = GetQuestBeatSaberPath();
            if (basePath != null)
            {
                return Path.Combine(basePath, "CustomLevels");
            }
            return null;
        }

        public static string GetModsPath()
        {
            string basePath = GetQuestBeatSaberPath();
            if (basePath != null)
            {
                return Path.Combine(basePath, "Mods");
            }
            return null;
        }

        public static bool IsQuestDeviceConnected()
        {
            // Check if we can access Quest storage
            string customSongsPath = GetCustomSongsPath();
            return !string.IsNullOrEmpty(customSongsPath) && Directory.Exists(customSongsPath);
        }

        public static void CopyMapToQuest(string mapFilePath, string destPath)
        {
            try
            {
                File.Copy(mapFilePath, destPath, true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to copy to Quest: {ex.Message}");
            }
        }
    }
}
