namespace LumenLabInstaller
{
    partial class LumenLabInstallerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LumenLabInstallerForm));
            btnDownload = new Button();
            pictureBox1 = new PictureBox();
            outputBox = new TextBox();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            ChkCustomizeConfiguration = new CheckBox();
            LblTotalLeds = new Label();
            LblMacAddress = new Label();
            TxtMacAddress = new TextBox();
            LblSerialBaud = new Label();
            LblBoundaries = new Label();
            TxtBound1 = new NumericUpDown();
            TxtBound2 = new NumericUpDown();
            TxtBound3 = new NumericUpDown();
            TxtSerialBaud = new NumericUpDown();
            TxtNumLeds = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TxtBound1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtSerialBaud).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtNumLeds).BeginInit();
            SuspendLayout();
            // 
            // btnDownload
            // 
            btnDownload.Cursor = Cursors.Hand;
            btnDownload.FlatStyle = FlatStyle.System;
            btnDownload.ForeColor = SystemColors.ActiveCaptionText;
            btnDownload.Location = new Point(725, 217);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(207, 26);
            btnDownload.TabIndex = 0;
            btnDownload.Text = "Install Latest Release";
            btnDownload.UseVisualStyleBackColor = true;
            btnDownload.Click += btnDownload_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(106, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(277, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // outputBox
            // 
            outputBox.BackColor = SystemColors.ControlDarkDark;
            outputBox.BorderStyle = BorderStyle.None;
            outputBox.Cursor = Cursors.IBeam;
            outputBox.Dock = DockStyle.Bottom;
            outputBox.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            outputBox.ForeColor = SystemColors.Window;
            outputBox.Location = new Point(0, 429);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Both;
            outputBox.Size = new Size(962, 192);
            outputBox.TabIndex = 2;
            outputBox.WordWrap = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(500, 51);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(432, 150);
            dataGridView1.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(500, 217);
            button1.Name = "button1";
            button1.Size = new Size(204, 26);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(962, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(92, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            // 
            // ChkCustomizeConfiguration
            // 
            ChkCustomizeConfiguration.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ChkCustomizeConfiguration.AutoSize = true;
            ChkCustomizeConfiguration.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkCustomizeConfiguration.Location = new Point(160, 167);
            ChkCustomizeConfiguration.Name = "ChkCustomizeConfiguration";
            ChkCustomizeConfiguration.Size = new Size(170, 21);
            ChkCustomizeConfiguration.TabIndex = 9;
            ChkCustomizeConfiguration.Text = "Customize Configuration";
            ChkCustomizeConfiguration.UseVisualStyleBackColor = true;
            ChkCustomizeConfiguration.CheckedChanged += ChkCustomizeConfiguration_CheckedChanged;
            // 
            // LblTotalLeds
            // 
            LblTotalLeds.AutoSize = true;
            LblTotalLeds.Enabled = false;
            LblTotalLeds.Location = new Point(105, 199);
            LblTotalLeds.Name = "LblTotalLeds";
            LblTotalLeds.Size = new Size(64, 15);
            LblTotalLeds.TabIndex = 11;
            LblTotalLeds.Text = "Total LEDs:";
            // 
            // LblMacAddress
            // 
            LblMacAddress.AutoSize = true;
            LblMacAddress.Enabled = false;
            LblMacAddress.Location = new Point(105, 230);
            LblMacAddress.Name = "LblMacAddress";
            LblMacAddress.Size = new Size(158, 15);
            LblMacAddress.TabIndex = 12;
            LblMacAddress.Text = "PS3 controller MAC Address:";
            // 
            // TxtMacAddress
            // 
            TxtMacAddress.Enabled = false;
            TxtMacAddress.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtMacAddress.Location = new Point(266, 226);
            TxtMacAddress.Name = "TxtMacAddress";
            TxtMacAddress.PlaceholderText = "00:00:00:00:00";
            TxtMacAddress.Size = new Size(130, 25);
            TxtMacAddress.TabIndex = 13;
            TxtMacAddress.Text = "00:00:00:00:00";
            // 
            // LblSerialBaud
            // 
            LblSerialBaud.AutoSize = true;
            LblSerialBaud.Enabled = false;
            LblSerialBaud.Location = new Point(105, 261);
            LblSerialBaud.Name = "LblSerialBaud";
            LblSerialBaud.Size = new Size(68, 15);
            LblSerialBaud.TabIndex = 14;
            LblSerialBaud.Text = "Serial Baud:";
            // 
            // LblBoundaries
            // 
            LblBoundaries.AutoSize = true;
            LblBoundaries.Enabled = false;
            LblBoundaries.Location = new Point(105, 291);
            LblBoundaries.Name = "LblBoundaries";
            LblBoundaries.Size = new Size(69, 15);
            LblBoundaries.TabIndex = 16;
            LblBoundaries.Text = "Boundaries:";
            // 
            // TxtBound1
            // 
            TxtBound1.Enabled = false;
            TxtBound1.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound1.Location = new Point(190, 287);
            TxtBound1.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound1.Name = "TxtBound1";
            TxtBound1.Size = new Size(65, 25);
            TxtBound1.TabIndex = 17;
            TxtBound1.Value = new decimal(new int[] { 75, 0, 0, 0 });
            // 
            // TxtBound2
            // 
            TxtBound2.Enabled = false;
            TxtBound2.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound2.Location = new Point(260, 287);
            TxtBound2.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound2.Name = "TxtBound2";
            TxtBound2.Size = new Size(65, 25);
            TxtBound2.TabIndex = 18;
            TxtBound2.Value = new decimal(new int[] { 150, 0, 0, 0 });
            // 
            // TxtBound3
            // 
            TxtBound3.Enabled = false;
            TxtBound3.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound3.Location = new Point(331, 287);
            TxtBound3.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound3.Name = "TxtBound3";
            TxtBound3.Size = new Size(65, 25);
            TxtBound3.TabIndex = 19;
            TxtBound3.Value = new decimal(new int[] { 225, 0, 0, 0 });
            // 
            // TxtSerialBaud
            // 
            TxtSerialBaud.Enabled = false;
            TxtSerialBaud.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtSerialBaud.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            TxtSerialBaud.Location = new Point(266, 256);
            TxtSerialBaud.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            TxtSerialBaud.Name = "TxtSerialBaud";
            TxtSerialBaud.Size = new Size(130, 25);
            TxtSerialBaud.TabIndex = 20;
            TxtSerialBaud.Value = new decimal(new int[] { 921600, 0, 0, 0 });
            // 
            // TxtNumLeds
            // 
            TxtNumLeds.Enabled = false;
            TxtNumLeds.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtNumLeds.Location = new Point(266, 195);
            TxtNumLeds.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            TxtNumLeds.Name = "TxtNumLeds";
            TxtNumLeds.Size = new Size(130, 25);
            TxtNumLeds.TabIndex = 21;
            TxtNumLeds.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // LumenLabInstallerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(962, 621);
            Controls.Add(TxtNumLeds);
            Controls.Add(TxtSerialBaud);
            Controls.Add(TxtBound3);
            Controls.Add(TxtBound2);
            Controls.Add(TxtBound1);
            Controls.Add(LblBoundaries);
            Controls.Add(LblSerialBaud);
            Controls.Add(TxtMacAddress);
            Controls.Add(LblMacAddress);
            Controls.Add(LblTotalLeds);
            Controls.Add(ChkCustomizeConfiguration);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(outputBox);
            Controls.Add(pictureBox1);
            Controls.Add(btnDownload);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "LumenLabInstallerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LumenLab Installer";
            Load += LumenLabInstallerForm_Shown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TxtBound1).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound2).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound3).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtSerialBaud).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtNumLeds).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDownload;
        private PictureBox pictureBox1;
        private TextBox outputBox;
        private DataGridView dataGridView1;
        private Button button1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private Label LblCustomizeConfig;
        private CheckBox ChkCustomizeConfiguration;
        private Label LblTotalLeds;
        private Label LblMacAddress;
        private TextBox TxtMacAddress;
        private Label LblSerialBaud;
        private Label LblBoundaries;
        private NumericUpDown TxtBound1;
        private NumericUpDown TxtBound2;
        private NumericUpDown TxtBound3;
        private NumericUpDown TxtSerialBaud;
        private NumericUpDown TxtNumLeds;
    }
}
