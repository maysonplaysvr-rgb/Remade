namespace BMSGEditor
{
    partial class EditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel gridPanel;
        private ToolStripStatusLabel statusLabel;
        private ComboBox noteTypeCombo;
        private ComboBox cutDirectionCombo;
        private TextBox currentTimeText;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "BMSG Editor";
            this.Size = new System.Drawing.Size(1400, 900);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // Menu strip
            MenuStrip menuStrip = new MenuStrip();
            
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add("&New", null, OnFileNew);
            fileMenu.DropDownItems.Add("&Open", null, OnFileOpen);
            fileMenu.DropDownItems.Add("&Save", null, OnFileSave);
            fileMenu.DropDownItems.Add("Save &As", null, OnFileSaveAs);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("E&xit", null, OnFileExit);
            
            ToolStripMenuItem editMenu = new ToolStripMenuItem("&Edit");
            editMenu.DropDownItems.Add("&Delete Selected", null, OnEditDelete);
            editMenu.DropDownItems.Add("Clear &All", null, OnEditClear);
            
            ToolStripMenuItem playMenu = new ToolStripMenuItem("&Play");
            playMenu.DropDownItems.Add("&Playtest", null, OnPlayPlaytest);
            playMenu.DropDownItems.Add(new ToolStripSeparator());
            playMenu.DropDownItems.Add("&Preview", null, OnPlayPreview);

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Help");
            helpMenu.DropDownItems.Add("&About", null, OnHelpAbout);

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(editMenu);
            menuStrip.Items.Add(playMenu);
            menuStrip.Items.Add(helpMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Status bar
            StatusStrip statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);

            // Split container for toolbar and editor
            SplitContainer mainSplit = new SplitContainer();
            mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            mainSplit.Margin = new System.Windows.Forms.Padding(0, 24, 0, 28);
            mainSplit.SplitterDistance = 150;
            mainSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;

            // Toolbar panel
            Panel toolbarPanel = new Panel();
            toolbarPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            toolbarPanel.AutoScroll = true;
            toolbarPanel.Padding = new System.Windows.Forms.Padding(10);

            // Note type selector
            Label noteTypeLabel = new Label() { Text = "Note Type:", Location = new System.Drawing.Point(10, 10), Width = 100 };
            noteTypeCombo = new ComboBox()
            {
                Location = new System.Drawing.Point(10, 30),
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Items = { "Red", "Blue" }
            };
            noteTypeCombo.SelectedIndex = 0;

            // Cut direction selector
            Label cutDirLabel = new Label() { Text = "Cut Direction:", Location = new System.Drawing.Point(10, 60), Width = 100 };
            cutDirectionCombo = new ComboBox()
            {
                Location = new System.Drawing.Point(10, 80),
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Items = { "Up", "Down", "Left", "Right", "Up-Left", "Up-Right", "Down-Left", "Down-Right", "Any" }
            };
            cutDirectionCombo.SelectedIndex = 0;

            // Time input
            Label timeLabel = new Label() { Text = "Time (s):", Location = new System.Drawing.Point(10, 110), Width = 100 };
            currentTimeText = new TextBox()
            {
                Location = new System.Drawing.Point(10, 130),
                Width = 130,
                Text = "0.0"
            };

            // Instructions
            Label instructionsLabel = new Label()
            {
                Text = "Click on grid to place notes\n\nLeft Click: Place\nRight Click: Delete\n\nUse toolbar to select\nnote type and direction",
                Location = new System.Drawing.Point(10, 170),
                Width = 130,
                Height = 100,
                AutoSize = false
            };

            toolbarPanel.Controls.Add(noteTypeLabel);
            toolbarPanel.Controls.Add(noteTypeCombo);
            toolbarPanel.Controls.Add(cutDirLabel);
            toolbarPanel.Controls.Add(cutDirectionCombo);
            toolbarPanel.Controls.Add(timeLabel);
            toolbarPanel.Controls.Add(currentTimeText);
            toolbarPanel.Controls.Add(instructionsLabel);

            // Grid panel for note placement
            gridPanel = new Panel();
            gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            gridPanel.BackColor = System.Drawing.Color.DarkGray;
            gridPanel.MouseClick += GridPanel_MouseClick;
            gridPanel.Paint += GridPanel_Paint;

            mainSplit.Panel1.Controls.Add(toolbarPanel);
            mainSplit.Panel2.Controls.Add(gridPanel);

            this.Controls.Add(mainSplit);
        }

        private void OnFileNew(object? sender, EventArgs e)
        {
            OnFileNew(sender, e);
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
                        OnFileOpen(sender, e);
                        statusLabel.Text = $"Loaded: {Path.GetFileName(ofd.FileName)}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading file: {ex.Message}", "Error");
                    }
                }
            }
        }

        private void OnFileSave(object? sender, EventArgs e)
        {
            OnFileSave(sender, e);
        }

        private void OnFileSaveAs(object? sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Beat Map Files (*.json)|*.json|All Files (*.*)|*.*";
                sfd.DefaultExt = ".json";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    OnFileSaveAs(sender, e);
                }
            }
        }

        private void OnEditDelete(object? sender, EventArgs e)
        {
            statusLabel.Text = "Delete feature coming soon";
        }

        private void OnEditClear(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Clear all notes?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                statusLabel.Text = "All notes cleared";
                gridPanel.Invalidate();
            }
        }

        private void OnPlayPlaytest(object? sender, EventArgs e)
        {
            statusLabel.Text = "Starting playtest...";
            MessageBox.Show("Playtest feature - will launch in Beat Saber", "Playtest");
        }

        private void OnPlayPreview(object? sender, EventArgs e)
        {
            statusLabel.Text = "Preview not yet implemented";
        }

        private void OnFileExit(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void OnHelpAbout(object? sender, EventArgs e)
        {
            MessageBox.Show("BMSG Editor v1.0\n\nA Beat Saber map editor\n\nFeatures:\n- Visual note placement\n- Playtest support\n- Map saving/loading\n\nCreated for Beat Saber modding", "About BMSG Editor");
        }

        private void GridPanel_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                statusLabel.Text = $"Note placed at ({e.X}, {e.Y})";
                gridPanel.Invalidate();
            }
            else if (e.Button == MouseButtons.Right)
            {
                statusLabel.Text = "Note deleted";
                gridPanel.Invalidate();
            }
        }

        private void GridPanel_Paint(object? sender, PaintEventArgs e)
        {
            // Draw grid
            e.Graphics.Clear(System.Drawing.Color.DarkGray);
            
            int cellWidth = gridPanel.Width / 4;
            int cellHeight = gridPanel.Height / 3;

            // Draw grid lines
            using (System.Drawing.Pen gridPen = new System.Drawing.Pen(System.Drawing.Color.Black, 2))
            {
                for (int i = 0; i <= 4; i++)
                {
                    e.Graphics.DrawLine(gridPen, i * cellWidth, 0, i * cellWidth, gridPanel.Height);
                }
                for (int i = 0; i <= 3; i++)
                {
                    e.Graphics.DrawLine(gridPen, 0, i * cellHeight, gridPanel.Width, i * cellHeight);
                }
            }

            // Draw sample notes
            using (System.Drawing.Brush redBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Red))
            using (System.Drawing.Brush blueBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Blue))
            {
                e.Graphics.FillEllipse(redBrush, cellWidth + 5, cellHeight + 5, 20, 20);
                e.Graphics.FillEllipse(blueBrush, cellWidth * 2 + 5, cellHeight * 2 + 5, 20, 20);
            }
        }
    }
}
