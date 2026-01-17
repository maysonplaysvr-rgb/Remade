namespace BMSGEditor
{
    public partial class EditorForm : Form
    {
        private BeatMap currentMap;
        private string currentFilePath = "";
        private List<(int x, int y, Note note)> placedNotes = new();

        public EditorForm()
        {
            InitializeComponent();
            currentMap = BeatMap.CreateNew();
        }

        private void OnFileNew(object? sender, EventArgs e)
        {
            if (currentMap.Notes.Count > 0)
            {
                if (MessageBox.Show("Create new map? Unsaved changes will be lost.", "New Map", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
            }
            
            currentMap = BeatMap.CreateNew();
            currentFilePath = "";
            placedNotes.Clear();
            statusLabel.Text = "New map created";
            gridPanel.Invalidate();
        }

        private void OnFileOpen(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Beat Map Files (*.json)|*.json|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(ofd.FileName);
                        currentMap = BeatMap.FromJson(json);
                        currentFilePath = ofd.FileName;
                        placedNotes.Clear();
                        statusLabel.Text = $"Loaded: {Path.GetFileName(ofd.FileName)} ({currentMap.Notes.Count} notes)";
                        gridPanel.Invalidate();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file: {ex.Message}", "Error");
                        statusLabel.Text = "Load failed";
                    }
                }
            }
        }

        private void OnFileSave(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                OnFileSaveAs(sender, e);
                return;
            }

            try
            {
                string json = currentMap.ToJson();
                File.WriteAllText(currentFilePath, json);
                statusLabel.Text = $"Saved: {Path.GetFileName(currentFilePath)}";
                MessageBox.Show("Map saved successfully!", "Save");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error");
                statusLabel.Text = "Save failed";
            }
        }

        private void OnFileSaveAs(object? sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Beat Map Files (*.json)|*.json|All Files (*.*)|*.*";
                sfd.DefaultExt = ".json";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentFilePath = sfd.FileName;
                        string json = currentMap.ToJson();
                        File.WriteAllText(currentFilePath, json);
                        statusLabel.Text = $"Saved as: {Path.GetFileName(currentFilePath)}";
                        MessageBox.Show("Map saved successfully!", "Save As");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}", "Error");
                        statusLabel.Text = "Save as failed";
                    }
                }
            }
        }

        private void OnPlayPlaytest(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("Please save the map before playtesting.", "Save First");
                return;
            }

            try
            {
                statusLabel.Text = "Starting playtest...";
                PlaytestManager.PlaytestMap(currentMap, currentFilePath);
                statusLabel.Text = "Playtest launched";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Playtest error: {ex.Message}", "Error");
                statusLabel.Text = "Playtest failed";
            }
        }

        private void GridPanel_MouseClick(object? sender, MouseEventArgs e)
        {
            if (noteTypeCombo == null || cutDirectionCombo == null)
                return;

            if (e.Button == MouseButtons.Left)
            {
                // Place note
                int lineIndex = e.X / (gridPanel.Width / 4);
                int lineLayer = e.Y / (gridPanel.Height / 3);
                
                if (lineIndex >= 0 && lineIndex < 4 && lineLayer >= 0 && lineLayer < 3)
                {
                    if (!float.TryParse(currentTimeText.Text, out float time))
                        time = 0f;

                    int noteType = noteTypeCombo.SelectedIndex;
                    int cutDir = cutDirectionCombo.SelectedIndex;

                    Note newNote = new Note(time, lineIndex, lineLayer, noteType, cutDir);
                    currentMap.Notes.Add(newNote);
                    placedNotes.Add((e.X, e.Y, newNote));

                    statusLabel.Text = $"Note placed at ({lineIndex}, {lineLayer}) - Time: {time}s - Total: {currentMap.Notes.Count}";
                    gridPanel.Invalidate();
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                // Delete note
                var noteToRemove = placedNotes.FirstOrDefault(n => 
                    Math.Abs(n.x - e.X) < 15 && Math.Abs(n.y - e.Y) < 15);

                if (noteToRemove.note != null)
                {
                    currentMap.Notes.Remove(noteToRemove.note);
                    placedNotes.Remove(noteToRemove);
                    statusLabel.Text = $"Note deleted - Total: {currentMap.Notes.Count}";
                    gridPanel.Invalidate();
                }
            }
        }
    }
}
