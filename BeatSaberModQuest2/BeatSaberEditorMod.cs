using System;
using System.Collections.Generic;

namespace BeatSaberModQuest2
{
    /// <summary>
    /// Main Beat Saber mod class for Quest 2 VR map editor
    /// </summary>
    public class BeatSaberEditorMod : MonoBehaviour
    {
        public static string ModName => "BMSG VR Editor";
        public static string Version => "1.0.0";

        private static VRController vrController;
        private static EditorUI editorUI;
        private static MapData currentMap;
        private static AudioSyncManager audioSync;
        private static BeatSaberGameManager gameManager;

        /// <summary>
        /// Initialize the mod on Beat Saber startup
        /// </summary>
        public static void OnModInit()
        {
            try
            {
                // Initialize game manager first
                gameManager = new BeatSaberGameManager();
                gameManager.OnGameInitialized += () => LogDebug("Beat Saber game initialized");

                // Initialize controllers
                vrController = new VRController();
                editorUI = new EditorUI();
                audioSync = new AudioSyncManager();
                currentMap = MapData.CreateNew();

                // Register VR input handlers
                vrController.OnTriggerPressed += HandleTriggerPress;
                vrController.OnGripPressed += HandleGripPress;
                vrController.OnMenuButtonPressed += HandleMenuButton;
                vrController.OnThumbstickMoved += HandleThumbstickInput;

                // Register audio sync events
                audioSync.OnBeatHit += HandleBeat;

                LogDebug("BMSG VR Editor initialized successfully");
                LogDebug($"Beat Saber version: {gameManager.GetGameVersion()}");
                LogDebug($"Audio track: {gameManager.GetCurrentTrackName()}");
            }
            catch (Exception ex)
            {
                LogError($"Failed to initialize mod: {ex.Message}\n{ex.StackTrace}");
            }
        }

        /// <summary>
        /// Main update loop (called every frame)
        /// </summary>
        public void Update()
        {
            try
            {
                vrController.UpdateControllers();
                editorUI.UpdateUI();
                audioSync.Update();
                gameManager.Update();
            }
            catch (Exception ex)
            {
                LogError($"Update error: {ex.Message}");
            }
        }

        /// <summary>
        /// Handle trigger button press (place note)
        /// </summary>
        private static void HandleTriggerPress(Hand hand, Vector3 controllerPos)
        {
            if (editorUI.IsEditorActive)
            {
                try
                {
                    // Get ray direction from controller
                    Vector3 rayDir = GetControllerForwardDirection(hand);
                    
                    // Raycast to grid
                    GridHitResult hitResult = RaycastToGrid(controllerPos, rayDir);
                    
                    if (hitResult.Hit)
                    {
                        // Create note at current beat time
                        float beatTime = audioSync.GetCurrentBeatTime();
                        Note newNote = new Note(
                            time: beatTime,
                            lineIndex: hitResult.LineIndex,
                            lineLayer: hitResult.LineLayer,
                            type: editorUI.SelectedNoteType,
                            cutDirection: editorUI.SelectedCutDirection
                        );

                        currentMap.Notes.Add(newNote);
                        editorUI.ShowNotification($"Note placed at {beatTime:F2}s - Total: {currentMap.Notes.Count}");
                        editorUI.OnNoteHit(hitResult.Position);
                        LogDebug($"Note placed: Line={hitResult.LineIndex}, Layer={hitResult.LineLayer}, Time={beatTime:F2}s");
                    }
                }
                catch (Exception ex)
                {
                    LogError($"Error placing note: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Handle grip button press (delete note)
        /// </summary>
        private static void HandleGripPress(Hand hand, Vector3 controllerPos)
        {
            if (editorUI.IsEditorActive)
            {
                try
                {
                    Vector3 rayDir = GetControllerForwardDirection(hand);
                    Note nearestNote = FindNearestNoteByRaycast(controllerPos, rayDir);
                    
                    if (nearestNote != null)
                    {
                        currentMap.Notes.Remove(nearestNote);
                        editorUI.ShowNotification("Note deleted");
                        LogDebug("Note deleted");
                    }
                    else
                    {
                        editorUI.ShowNotification("No note under cursor");
                    }
                }
                catch (Exception ex)
                {
                    LogError($"Error deleting note: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Handle menu button press (open editor menu)
        /// </summary>
        private static void HandleMenuButton()
        {
            editorUI.ToggleEditorMenu();
            LogDebug("Editor menu toggled");
        }

        /// <summary>
        /// Handle thumbstick input for navigation
        /// </summary>
        private static void HandleThumbstickInput(Hand hand, Vector3 input)
        {
            if (editorUI.IsEditorActive && Math.Abs(input.X) > 0.5f)
            {
                // Rotate through cut directions
                int newDir = (int)(input.X > 0 ? 
                    (editorUI.SelectedCutDirection + 1) % 9 : 
                    (editorUI.SelectedCutDirection - 1 + 9) % 9);
                editorUI.SelectCutDirection(newDir);
            }
        }

        /// <summary>
        /// Handle beat hit event for audio sync
        /// </summary>
        private static void HandleBeat(float beatTime)
        {
            // Could trigger visual feedback here
            LogDebug($"Beat hit at {beatTime:F2}s");
        }

        /// <summary>
        /// Save current map to Quest 2 storage
        /// </summary>
        public static void SaveMap(string mapName)
        {
            try
            {
                string mapPath = GetMapStoragePath(mapName);
                string json = currentMap.ToJson();
                System.IO.File.WriteAllText(mapPath, json);
                editorUI.ShowNotification($"Map saved: {mapName}");
                LogDebug($"Map saved to {mapPath}");
            }
            catch (Exception ex)
            {
                editorUI.ShowNotification($"Save failed: {ex.Message}");
                LogError($"Failed to save map: {ex.Message}");
            }
        }

        /// <summary>
        /// Load map from Quest 2 storage
        /// </summary>
        public static void LoadMap(string mapName)
        {
            try
            {
                string mapPath = GetMapStoragePath(mapName);
                string json = System.IO.File.ReadAllText(mapPath);
                currentMap = MapData.FromJson(json);
                editorUI.ShowNotification($"Map loaded: {mapName}");
                LogDebug($"Map loaded from {mapPath}");
            }
            catch (Exception ex)
            {
                editorUI.ShowNotification($"Load failed: {ex.Message}");
                LogError($"Failed to load map: {ex.Message}");
            }
        }

        // Helper methods
        private static Vector3 GetControllerForwardDirection(Hand hand)
        {
            if (hand == Hand.Left)
                return vrController.GetLeftHandRotation();
            else
                return vrController.GetRightHandRotation();
        }

        private static GridHitResult RaycastToGrid(Vector3 origin, Vector3 direction)
        {
            // Raycast against grid plane to find intersection
            float gridDistance = 2.0f; // Grid plane distance
            Vector3 hitPoint = new Vector3
            {
                X = origin.X + direction.X * gridDistance,
                Y = origin.Y + direction.Y * gridDistance,
                Z = origin.Z + direction.Z * gridDistance
            };

            // Convert to grid coordinates
            int lineIndex = Math.Max(0, Math.Min(3, (int)((hitPoint.X + 0.3f) / 0.2f)));
            int lineLayer = Math.Max(0, Math.Min(2, (int)((1 - hitPoint.Y) / 0.2f)));

            return new GridHitResult
            {
                Hit = true,
                Position = hitPoint,
                LineIndex = lineIndex,
                LineLayer = lineLayer
            };
        }

        private static Note FindNearestNoteByRaycast(Vector3 origin, Vector3 direction)
        {
            Note nearest = null;
            float nearestDistance = float.MaxValue;

            foreach (var note in currentMap.Notes)
            {
                // Distance from ray to note position
                float distance = Vector3.Distance(origin, new Vector3 { X = note.LineIndex * 0.2f, Y = note.LineLayer * 0.2f, Z = 0 });
                if (distance < nearestDistance && distance < 0.5f) // 0.5m threshold
                {
                    nearest = note;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        private static string GetMapStoragePath(string mapName) => $"/sdcard/BMSG/{mapName}.json";

        private static void LogDebug(string message) => Console.WriteLine($"[BMSG] {message}");
        private static void LogError(string message) => Console.WriteLine($"[BMSG ERROR] {message}");
    }

    /// <summary>
    /// Grid raycast hit result
    /// </summary>
    public struct GridHitResult
    {
        public bool Hit { get; set; }
        public Vector3 Position { get; set; }
        public int LineIndex { get; set; }
        public int LineLayer { get; set; }
    }

    /// <summary>
    /// Base MonoBehaviour for Unity integration
    /// </summary>
    public abstract class MonoBehaviour
    {
        public virtual void Update() { }
    }
}
