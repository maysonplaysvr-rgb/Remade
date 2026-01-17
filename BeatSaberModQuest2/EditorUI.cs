using System;
using System.Collections.Generic;

namespace BeatSaberModQuest2
{
    /// <summary>
    /// In-VR UI system with 3D rendering for the map editor
    /// </summary>
    public class EditorUI
    {
        public bool IsEditorActive { get; private set; } = false;
        public int SelectedNoteType { get; set; } = 0; // 0=Red, 1=Blue
        public int SelectedCutDirection { get; set; } = 0; // 0-8 directions

        private Queue<string> notifications = new Queue<string>();
        private float notificationDuration = 3f;
        private float notificationTimer = 0f;
        private List<VRUIElement> uiElements = new List<VRUIElement>();
        private VRGridDisplay gridDisplay;

        public EditorUI()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Create 3D UI elements in VR space
            CreateMainMenu();
            gridDisplay = new VRGridDisplay();
        }

        /// <summary>
        /// Create main editor menu UI
        /// </summary>
        private void CreateMainMenu()
        {
            // Main menu positioned in front of user
            VRUIElement mainMenu = new VRUIElement
            {
                Position = new Vector3 { X = 0, Y = 1.2f, Z = -1.5f },
                Scale = new Vector3 { X = 1f, Y = 1f, Z = 1f },
                IsVisible = false
            };

            // Note type selector button
            VRUIButton noteTypeBtn = new VRUIButton
            {
                Position = new Vector3 { X = -0.3f, Y = 0.3f, Z = 0 },
                Label = "Note Type: Red",
                OnClick = () => SelectNoteType((SelectedNoteType + 1) % 2)
            };
            uiElements.Add(noteTypeBtn);

            // Cut direction selector button
            VRUIButton cutDirBtn = new VRUIButton
            {
                Position = new Vector3 { X = 0.3f, Y = 0.3f, Z = 0 },
                Label = "Direction: Up",
                OnClick = () => SelectCutDirection((SelectedCutDirection + 1) % 9)
            };
            uiElements.Add(cutDirBtn);

            // Save button
            VRUIButton saveBtn = new VRUIButton
            {
                Position = new Vector3 { X = -0.3f, Y = -0.3f, Z = 0 },
                Label = "Save Map",
                OnClick = () => ShowNotification("Save map (not yet implemented)")
            };
            uiElements.Add(saveBtn);

            // Load button
            VRUIButton loadBtn = new VRUIButton
            {
                Position = new Vector3 { X = 0.3f, Y = -0.3f, Z = 0 },
                Label = "Load Map",
                OnClick = () => ShowNotification("Load map (not yet implemented)")
            };
            uiElements.Add(loadBtn);

            Console.WriteLine("[EditorUI] Main menu created with 4 buttons");
        }

        /// <summary>
        /// Toggle the editor menu visibility
        /// </summary>
        public void ToggleEditorMenu()
        {
            IsEditorActive = !IsEditorActive;
            if (IsEditorActive)
            {
                ShowNotification("Editor opened");
                RenderEditorMenu();
            }
            else
            {
                ShowNotification("Editor closed");
            }
        }

        /// <summary>
        /// Render the main editor menu in 3D VR space
        /// </summary>
        private void RenderEditorMenu()
        {
            Console.WriteLine("[EditorUI] Rendering editor menu");

            // Create canvas at arm's reach
            float distance = 1.5f;
            Vector3 canvasPosition = new Vector3 { X = 0, Y = 1.2f, Z = -distance };

            // Render grid
            if (gridDisplay != null)
            {
                gridDisplay.Render(canvasPosition);
            }

            // Render UI buttons
            foreach (var element in uiElements)
            {
                if (element is VRUIButton btn)
                {
                    Vector3 worldPos = new Vector3
                    {
                        X = canvasPosition.X + btn.Position.X,
                        Y = canvasPosition.Y + btn.Position.Y,
                        Z = canvasPosition.Z + btn.Position.Z
                    };
                    RenderButton(btn, worldPos);
                }
            }
        }

        private void RenderButton(VRUIButton btn, Vector3 worldPos)
        {
            // Render 3D button quad in VR space
            Console.WriteLine($"[EditorUI] Rendering button '{btn.Label}' at ({worldPos.X:F2}, {worldPos.Y:F2}, {worldPos.Z:F2})");
            // In actual implementation, would use Unity/Vulkan to render quad
        }

        /// <summary>
        /// Show a temporary notification
        /// </summary>
        public void ShowNotification(string message)
        {
            notifications.Enqueue(message);
            notificationTimer = notificationDuration;
            Console.WriteLine($"[NOTIFICATION] {message}");
        }

        /// <summary>
        /// Update and render UI (call every frame)
        /// </summary>
        public void UpdateUI()
        {
            if (IsEditorActive)
            {
                RenderEditorMenu();
            }

            // Update notifications
            if (notificationTimer > 0)
            {
                notificationTimer -= Time.DeltaTime;
                RenderNotifications();
            }
        }

        private void RenderNotifications()
        {
            if (notifications.Count > 0)
            {
                string currentNotification = notifications.Peek();
                Console.WriteLine($"[UI NOTIFICATION] {currentNotification}");
                
                if (notificationTimer <= 0)
                {
                    notifications.Dequeue();
                }
            }
        }

        public void SelectNoteType(int type)
        {
            SelectedNoteType = Math.Min(Math.Max(type, 0), 1);
            ShowNotification($"Note type: {(SelectedNoteType == 0 ? "Red" : "Blue")}");
        }

        public void SelectCutDirection(int direction)
        {
            SelectedCutDirection = Math.Min(Math.Max(direction, 0), 8);
            string[] directions = { "Up", "Down", "Left", "Right", "UpLeft", "UpRight", "DownLeft", "DownRight", "Any" };
            ShowNotification($"Direction: {directions[SelectedCutDirection]}");
        }

        public void OnNoteHit(Vector3 position)
        {
            // Visual feedback when note is placed
            Console.WriteLine($"[EditorUI] Note hit feedback at {position}");
        }
    }

    /// <summary>
    /// Base VR UI element
    /// </summary>
    public class VRUIElement
    {
        public Vector3 Position { get; set; }
        public Vector3 Scale { get; set; } = new Vector3 { X = 1, Y = 1, Z = 1 };
        public bool IsVisible { get; set; } = true;
    }

    /// <summary>
    /// Interactive VR button
    /// </summary>
    public class VRUIButton : VRUIElement
    {
        public string Label { get; set; }
        public Action OnClick { get; set; }

        public void Click()
        {
            OnClick?.Invoke();
        }
    }

    /// <summary>
    /// 3D grid display for note placement
    /// </summary>
    public class VRGridDisplay
    {
        private Vector3[,] gridPositions = new Vector3[4, 3];
        private const float CELL_WIDTH = 0.2f;
        private const float CELL_HEIGHT = 0.2f;

        public void Render(Vector3 basePosition)
        {
            Console.WriteLine("[VRGridDisplay] Rendering 4x3 note placement grid");

            // Calculate grid cell positions
            for (int x = 0; x < 4; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    gridPositions[x, y] = new Vector3
                    {
                        X = basePosition.X + (x - 1.5f) * CELL_WIDTH,
                        Y = basePosition.Y + (1 - y) * CELL_HEIGHT,
                        Z = basePosition.Z
                    };
                }
            }
        }

        public Vector3 GetGridPosition(int lineIndex, int lineLayer)
        {
            if (lineIndex >= 0 && lineIndex < 4 && lineLayer >= 0 && lineLayer < 3)
            {
                return gridPositions[lineIndex, lineLayer];
            }
            return new Vector3();
        }
    }

    // Placeholder for Time delta
    public static class Time
    {
        public static float DeltaTime => 0.016f; // ~60 FPS
    }
}
