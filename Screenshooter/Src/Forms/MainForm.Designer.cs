namespace ScreenshotTool
{
    partial class MainForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.pBox = new BufferedPictureBox();
            this.bSave = new System.Windows.Forms.Button();
            this.bPrevious = new System.Windows.Forms.Button();
            this.bNext = new System.Windows.Forms.Button();
            this.bDelete = new System.Windows.Forms.Button();
            this.HudDisappearance = new System.Windows.Forms.Timer(this.components);
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showFolderMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeFolderMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.imageToClipboardMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileToClipboardMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pathToClipboardMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.noneMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.cropMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.drawMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.colorPickerMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.textRecognitionMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.chooseColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.extrasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.KeybindingsMenuEntry = new System.Windows.Forms.ToolStripMenuItem();
            this.gifEncodingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topMostToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pBox)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pBox
            // 
            this.pBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pBox.Location = new System.Drawing.Point(24, 52);
            this.pBox.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.pBox.Name = "pBox";
            this.pBox.Size = new System.Drawing.Size(1488, 446);
            this.pBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pBox.TabIndex = 1;
            this.pBox.TabStop = false;
            this.pBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PBox_Paint);
            this.pBox.MouseClick += new System.Windows.Forms.MouseEventHandler(this.PBox_MouseClick);
            this.pBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PBox_MouseDown);
            this.pBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PBox_MouseMove);
            this.pBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PBox_MouseUp);
            // 
            // bSave
            // 
            this.bSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.bSave.Location = new System.Drawing.Point(568, 510);
            this.bSave.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.bSave.Name = "bSave";
            this.bSave.Size = new System.Drawing.Size(204, 44);
            this.bSave.TabIndex = 2;
            this.bSave.Text = "Save";
            this.bSave.UseVisualStyleBackColor = true;
            this.bSave.Click += new System.EventHandler(this.BSave_Click);
            // 
            // bPrevious
            // 
            this.bPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.bPrevious.Location = new System.Drawing.Point(24, 510);
            this.bPrevious.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.bPrevious.Name = "bPrevious";
            this.bPrevious.Size = new System.Drawing.Size(532, 44);
            this.bPrevious.TabIndex = 3;
            this.bPrevious.Text = "<";
            this.bPrevious.UseVisualStyleBackColor = true;
            this.bPrevious.Click += new System.EventHandler(this.BPrevious_Click);
            // 
            // bNext
            // 
            this.bNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.bNext.Location = new System.Drawing.Point(1000, 510);
            this.bNext.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.bNext.Name = "bNext";
            this.bNext.Size = new System.Drawing.Size(512, 44);
            this.bNext.TabIndex = 4;
            this.bNext.Text = ">";
            this.bNext.UseVisualStyleBackColor = true;
            this.bNext.Click += new System.EventHandler(this.BNext_Click);
            // 
            // bDelete
            // 
            this.bDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.bDelete.Location = new System.Drawing.Point(784, 510);
            this.bDelete.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.bDelete.Name = "bDelete";
            this.bDelete.Size = new System.Drawing.Size(204, 44);
            this.bDelete.TabIndex = 9;
            this.bDelete.Text = "Delete";
            this.bDelete.UseVisualStyleBackColor = true;
            this.bDelete.Click += new System.EventHandler(this.BDelete_Click);
            // 
            // HudDisappearance
            // 
            this.HudDisappearance.Enabled = true;
            this.HudDisappearance.Tick += new System.EventHandler(this.HudDisappearance_Tick);
            // 
            // menuStrip
            // 
            this.menuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem,
            this.editMenuItem,
            this.extrasToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.menuStrip.Size = new System.Drawing.Size(1536, 44);
            this.menuStrip.TabIndex = 10;
            this.menuStrip.Text = "menuStrip";
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showFolderMenuItem,
            this.changeFolderMenuItem,
            this.toolStripSeparator,
            this.imageToClipboardMenuItem,
            this.fileToClipboardMenuItem,
            this.pathToClipboardMenuItem,
            this.toolStripSeparator2,
            this.exitMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Size = new System.Drawing.Size(71, 36);
            this.fileMenuItem.Text = "File";
            // 
            // showFolderMenuItem
            // 
            this.showFolderMenuItem.Name = "showFolderMenuItem";
            this.showFolderMenuItem.Size = new System.Drawing.Size(352, 44);
            this.showFolderMenuItem.Text = "Show in Explorer";
            this.showFolderMenuItem.Click += new System.EventHandler(this.ShowFolderToolStripMenuItem_Click);
            // 
            // changeFolderMenuItem
            // 
            this.changeFolderMenuItem.Name = "changeFolderMenuItem";
            this.changeFolderMenuItem.Size = new System.Drawing.Size(352, 44);
            this.changeFolderMenuItem.Text = "Change Folder";
            this.changeFolderMenuItem.Click += new System.EventHandler(this.ChangeFolderToolStripMenuItem_Click);
            // 
            // toolStripSeparator
            // 
            this.toolStripSeparator.Name = "toolStripSeparator";
            this.toolStripSeparator.Size = new System.Drawing.Size(349, 6);
            // 
            // imageToClipboardMenuItem
            // 
            this.imageToClipboardMenuItem.Name = "imageToClipboardMenuItem";
            this.imageToClipboardMenuItem.Size = new System.Drawing.Size(352, 44);
            this.imageToClipboardMenuItem.Text = "Image to Clipboard";
            this.imageToClipboardMenuItem.Click += new System.EventHandler(this.ImageToClipboardToolStripMenuItem_Click);
            // 
            // fileToClipboardMenuItem
            // 
            this.fileToClipboardMenuItem.Name = "fileToClipboardMenuItem";
            this.fileToClipboardMenuItem.Size = new System.Drawing.Size(352, 44);
            this.fileToClipboardMenuItem.Text = "File to Clipboard";
            this.fileToClipboardMenuItem.Click += new System.EventHandler(this.FileToClipboardToolStripMenuItem_Click);
            // 
            // pathToClipboardMenuItem
            // 
            this.pathToClipboardMenuItem.Name = "pathToClipboardMenuItem";
            this.pathToClipboardMenuItem.Size = new System.Drawing.Size(352, 44);
            this.pathToClipboardMenuItem.Text = "Path to Clipboard";
            this.pathToClipboardMenuItem.Click += new System.EventHandler(this.PathToClipboardToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(349, 6);
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Size = new System.Drawing.Size(352, 44);
            this.exitMenuItem.Text = "Exit";
            this.exitMenuItem.Click += new System.EventHandler(this.BeendenToolStripMenuItem_Click);
            // 
            // editMenuItem
            // 
            this.editMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.noneMenuItem,
            this.toolStripSeparator4,
            this.cropMenuItem,
            this.drawMenuItem,
            this.toolStripSeparator3,
            this.colorPickerMenuItem,
            this.textRecognitionMenuItem,
            this.toolStripSeparator1,
            this.chooseColorMenuItem});
            this.editMenuItem.Name = "editMenuItem";
            this.editMenuItem.Size = new System.Drawing.Size(97, 36);
            this.editMenuItem.Text = "Mode";
            // 
            // noneMenuItem
            // 
            this.noneMenuItem.CheckOnClick = true;
            this.noneMenuItem.Name = "noneMenuItem";
            this.noneMenuItem.Size = new System.Drawing.Size(324, 44);
            this.noneMenuItem.Text = "None";
            this.noneMenuItem.Click += new System.EventHandler(this.NoneMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(321, 6);
            // 
            // cropMenuItem
            // 
            this.cropMenuItem.CheckOnClick = true;
            this.cropMenuItem.Name = "cropMenuItem";
            this.cropMenuItem.Size = new System.Drawing.Size(324, 44);
            this.cropMenuItem.Text = "Crop";
            this.cropMenuItem.Click += new System.EventHandler(this.CropMenuItem_Click);
            // 
            // drawMenuItem
            // 
            this.drawMenuItem.CheckOnClick = true;
            this.drawMenuItem.Name = "drawMenuItem";
            this.drawMenuItem.Size = new System.Drawing.Size(324, 44);
            this.drawMenuItem.Text = "Draw";
            this.drawMenuItem.Click += new System.EventHandler(this.DrawMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(321, 6);
            // 
            // colorPickerMenuItem
            // 
            this.colorPickerMenuItem.Name = "colorPickerMenuItem";
            this.colorPickerMenuItem.Size = new System.Drawing.Size(324, 44);
            this.colorPickerMenuItem.Text = "ColorViewer";
            this.colorPickerMenuItem.Click += new System.EventHandler(this.ColorPickerMenuItem_Click);
            // 
            // textRecognitionMenuItem
            // 
            this.textRecognitionMenuItem.Name = "textRecognitionMenuItem";
            this.textRecognitionMenuItem.Size = new System.Drawing.Size(324, 44);
            this.textRecognitionMenuItem.Text = "Text Recognition";
            this.textRecognitionMenuItem.Click += new System.EventHandler(this.TextRecognitionToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(321, 6);
            // 
            // chooseColorMenuItem
            // 
            this.chooseColorMenuItem.Name = "chooseColorMenuItem";
            this.chooseColorMenuItem.Size = new System.Drawing.Size(324, 44);
            this.chooseColorMenuItem.Text = "Choose Color";
            this.chooseColorMenuItem.Click += new System.EventHandler(this.ChooseColorMenuItem_Click);
            // 
            // extrasToolStripMenuItem
            // 
            this.extrasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.KeybindingsMenuEntry,
            this.gifEncodingToolStripMenuItem,
            this.topMostToolStripMenuItem});
            this.extrasToolStripMenuItem.Name = "extrasToolStripMenuItem";
            this.extrasToolStripMenuItem.Size = new System.Drawing.Size(118, 36);
            this.extrasToolStripMenuItem.Text = "Options";
            // 
            // KeybindingsMenuEntry
            // 
            this.KeybindingsMenuEntry.Name = "KeybindingsMenuEntry";
            this.KeybindingsMenuEntry.Size = new System.Drawing.Size(283, 44);
            this.KeybindingsMenuEntry.Text = "Keybindings";
            this.KeybindingsMenuEntry.Click += new System.EventHandler(this.KeybindingsToolStripMenuItem_Click);
            // 
            // gifEncodingToolStripMenuItem
            // 
            this.gifEncodingToolStripMenuItem.Name = "gifEncodingToolStripMenuItem";
            this.gifEncodingToolStripMenuItem.Size = new System.Drawing.Size(283, 44);
            this.gifEncodingToolStripMenuItem.Text = "Gif Encoding";
            // 
            // topMostToolStripMenuItem
            // 
            this.topMostToolStripMenuItem.CheckOnClick = true;
            this.topMostToolStripMenuItem.Name = "topMostToolStripMenuItem";
            this.topMostToolStripMenuItem.Size = new System.Drawing.Size(283, 44);
            this.topMostToolStripMenuItem.Text = "Top Most";
            this.topMostToolStripMenuItem.CheckedChanged += new System.EventHandler(this.topMostToolStripMenuItem_CheckedChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1536, 577);
            this.Controls.Add(this.bDelete);
            this.Controls.Add(this.bNext);
            this.Controls.Add(this.bPrevious);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.pBox);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MinimumSize = new System.Drawing.Size(38, 163);
            this.Name = "MainForm";
            this.Text = "Screenshooter";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResizeEnd += new System.EventHandler(this.Form1_ResizeEnd);
            this.SizeChanged += new System.EventHandler(this.MainForm_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.pBox)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private BufferedPictureBox pBox;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.Button bPrevious;
        private System.Windows.Forms.Button bNext;
        private System.Windows.Forms.Button bDelete;
        private System.Windows.Forms.Timer HudDisappearance;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editMenuItem;
        private System.Windows.Forms.ToolStripMenuItem extrasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem KeybindingsMenuEntry;
        private System.Windows.Forms.ToolStripMenuItem fileToClipboardMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pathToClipboardMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showFolderMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeFolderMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageToClipboardMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cropMenuItem;
        private System.Windows.Forms.ToolStripMenuItem drawMenuItem;
        private System.Windows.Forms.ToolStripMenuItem colorPickerMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem chooseColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem noneMenuItem;
        private System.Windows.Forms.ToolStripMenuItem textRecognitionMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem gifEncodingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem topMostToolStripMenuItem;
    }
}

