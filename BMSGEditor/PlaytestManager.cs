using System;
using System.Diagnostics;
using System.IO;

namespace BMSGEditor
{
    public class PlaytestManager
    {
        private static string BeatSaberPath
        {
            get
            {
                string steamPath = @"C:\Program Files (x86)\Steam\steamapps\common\Beat Saber";
                if (Directory.Exists(steamPath))
                    return steamPath;

                // Alternative paths
                string[] altPaths = new[]
                {
                    @"C:\Games\Beat Saber",
                    @"D:\SteamLibrary\steamapps\common\Beat Saber",
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam", "steamapps", "common", "Beat Saber")
                };

                foreach (var path in altPaths)
                {
                    if (Directory.Exists(path))
                        return path;
                }

                return null;
            }
        }

        public static void PlaytestMap(BeatMap map, string mapFilePath)
        {
            try
            {
                string beatSaberPath = BeatSaberPath;
                if (string.IsNullOrEmpty(beatSaberPath) || !Directory.Exists(beatSaberPath))
                {
                    throw new Exception("Beat Saber installation not found. Please verify your Beat Saber path.");
                }

                string customSongsPath = Path.Combine(beatSaberPath, "Beat Saber_Data", "CustomLevels");
                if (!Directory.Exists(customSongsPath))
                {
                    Directory.CreateDirectory(customSongsPath);
                }

                // Create a temporary test folder
                string testMapFolder = Path.Combine(customSongsPath, "BMSG_Test_" + Guid.NewGuid().ToString().Substring(0, 8));
                Directory.CreateDirectory(testMapFolder);

                // Copy map file
                string mapFileName = Path.GetFileName(mapFilePath);
                string destMapPath = Path.Combine(testMapFolder, mapFileName);
                File.Copy(mapFilePath, destMapPath, true);

                // Launch Beat Saber
                string beatSaberExe = Path.Combine(beatSaberPath, "Beat Saber.exe");
                if (File.Exists(beatSaberExe))
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = beatSaberExe,
                        WorkingDirectory = beatSaberPath,
                        Arguments = $"--headlessMode"
                    };
                    Process.Start(psi);
                }
                else
                {
                    throw new Exception("Beat Saber executable not found.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Playtest failed: {ex.Message}");
            }
        }
    }
}
