using System.Windows.Forms;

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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LumenLabInstallerForm));
            BtnFlashFirmware = new Button();
            pictureBox1 = new PictureBox();
            outputBox = new TextBox();
            DgvGitHubReleases = new DataGridView();
            BtnSync = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            LoadControllerSettingsToolStripMenuItem = new ToolStripMenuItem();
            SaveControllerSettingsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            toggleDebugWindowToolStripMenuItem = new ToolStripMenuItem();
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
            contextMenuStrip1 = new ContextMenuStrip(components);
            groupBox1 = new GroupBox();
            LblControllerType = new Label();
            RadPS4 = new RadioButton();
            RadPS3 = new RadioButton();
            LblInstalledVersion = new RichTextBox();
            LblLatestRelease = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            ChkClearMemory = new CheckBox();
            LblUpdateAlert = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DgvGitHubReleases).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TxtBound1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtSerialBaud).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtNumLeds).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnFlashFirmware
            // 
            BtnFlashFirmware.Cursor = Cursors.Hand;
            BtnFlashFirmware.Enabled = false;
            BtnFlashFirmware.FlatStyle = FlatStyle.System;
            BtnFlashFirmware.ForeColor = SystemColors.ActiveCaptionText;
            BtnFlashFirmware.Location = new Point(683, 292);
            BtnFlashFirmware.Name = "BtnFlashFirmware";
            BtnFlashFirmware.Size = new Size(187, 26);
            BtnFlashFirmware.TabIndex = 0;
            BtnFlashFirmware.Text = "Install Latest Release";
            BtnFlashFirmware.UseVisualStyleBackColor = true;
            BtnFlashFirmware.Click += BtnFlashFirmware_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(77, 47);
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
            outputBox.Location = new Point(0, 366);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Both;
            outputBox.Size = new Size(944, 200);
            outputBox.TabIndex = 2;
            outputBox.WordWrap = false;
            // 
            // DgvGitHubReleases
            // 
            DgvGitHubReleases.BackgroundColor = SystemColors.ControlDarkDark;
            DgvGitHubReleases.BorderStyle = BorderStyle.None;
            DgvGitHubReleases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvGitHubReleases.Location = new Point(466, 115);
            DgvGitHubReleases.Name = "DgvGitHubReleases";
            DgvGitHubReleases.Size = new Size(432, 165);
            DgvGitHubReleases.TabIndex = 3;
            // 
            // BtnSync
            // 
            BtnSync.Enabled = false;
            BtnSync.Location = new Point(487, 292);
            BtnSync.Name = "BtnSync";
            BtnSync.Size = new Size(174, 26);
            BtnSync.TabIndex = 4;
            BtnSync.Text = "Scan Devices";
            BtnSync.UseVisualStyleBackColor = true;
            BtnSync.Click += BtnSync_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, viewToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(944, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { LoadControllerSettingsToolStripMenuItem, SaveControllerSettingsToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // LoadControllerSettingsToolStripMenuItem
            // 
            LoadControllerSettingsToolStripMenuItem.Name = "LoadControllerSettingsToolStripMenuItem";
            LoadControllerSettingsToolStripMenuItem.Size = new Size(201, 22);
            LoadControllerSettingsToolStripMenuItem.Text = "Load Controller Settings";
            LoadControllerSettingsToolStripMenuItem.Click += LoadControllerSettingsToolStripMenuItem_Click;
            // 
            // SaveControllerSettingsToolStripMenuItem
            // 
            SaveControllerSettingsToolStripMenuItem.Name = "SaveControllerSettingsToolStripMenuItem";
            SaveControllerSettingsToolStripMenuItem.Size = new Size(201, 22);
            SaveControllerSettingsToolStripMenuItem.Text = "Save Controller Settings";
            SaveControllerSettingsToolStripMenuItem.Click += SaveControllerSettingsToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(198, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(201, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toggleDebugWindowToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // toggleDebugWindowToolStripMenuItem
            // 
            toggleDebugWindowToolStripMenuItem.Checked = true;
            toggleDebugWindowToolStripMenuItem.CheckState = CheckState.Checked;
            toggleDebugWindowToolStripMenuItem.Name = "toggleDebugWindowToolStripMenuItem";
            toggleDebugWindowToolStripMenuItem.Size = new Size(143, 22);
            toggleDebugWindowToolStripMenuItem.Text = "Verbose Logs";
            toggleDebugWindowToolStripMenuItem.Click += toggleDebugWindowToolStripMenuItem_Click;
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
            ChkCustomizeConfiguration.Location = new Point(97, -11);
            ChkCustomizeConfiguration.Margin = new Padding(10);
            ChkCustomizeConfiguration.Name = "ChkCustomizeConfiguration";
            ChkCustomizeConfiguration.Padding = new Padding(10);
            ChkCustomizeConfiguration.Size = new Size(190, 41);
            ChkCustomizeConfiguration.TabIndex = 9;
            ChkCustomizeConfiguration.Text = "Customize Configuration";
            ChkCustomizeConfiguration.TextAlign = ContentAlignment.MiddleCenter;
            ChkCustomizeConfiguration.UseVisualStyleBackColor = true;
            ChkCustomizeConfiguration.CheckedChanged += ChkCustomizeConfiguration_CheckedChanged;
            // 
            // LblTotalLeds
            // 
            LblTotalLeds.AutoSize = true;
            LblTotalLeds.Enabled = false;
            LblTotalLeds.Location = new Point(40, 40);
            LblTotalLeds.Name = "LblTotalLeds";
            LblTotalLeds.Size = new Size(64, 15);
            LblTotalLeds.TabIndex = 11;
            LblTotalLeds.Text = "Total LEDs:";
            // 
            // LblMacAddress
            // 
            LblMacAddress.AutoSize = true;
            LblMacAddress.Enabled = false;
            LblMacAddress.Location = new Point(40, 101);
            LblMacAddress.Name = "LblMacAddress";
            LblMacAddress.Size = new Size(158, 15);
            LblMacAddress.TabIndex = 12;
            LblMacAddress.Text = "PS3 controller MAC Address:";
            // 
            // TxtMacAddress
            // 
            TxtMacAddress.Enabled = false;
            TxtMacAddress.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtMacAddress.Location = new Point(201, 97);
            TxtMacAddress.Name = "TxtMacAddress";
            TxtMacAddress.PlaceholderText = "00:00:00:00:00:00";
            TxtMacAddress.Size = new Size(147, 25);
            TxtMacAddress.TabIndex = 13;
            TxtMacAddress.Text = "00:00:00:00:00:00";
            TxtMacAddress.TextChanged += TxtMacAddress_TextChanged;
            // 
            // LblSerialBaud
            // 
            LblSerialBaud.AutoSize = true;
            LblSerialBaud.Enabled = false;
            LblSerialBaud.Location = new Point(40, 132);
            LblSerialBaud.Name = "LblSerialBaud";
            LblSerialBaud.Size = new Size(68, 15);
            LblSerialBaud.TabIndex = 14;
            LblSerialBaud.Text = "Serial Baud:";
            // 
            // LblBoundaries
            // 
            LblBoundaries.AutoSize = true;
            LblBoundaries.Enabled = false;
            LblBoundaries.Location = new Point(40, 162);
            LblBoundaries.Name = "LblBoundaries";
            LblBoundaries.Size = new Size(69, 15);
            LblBoundaries.TabIndex = 16;
            LblBoundaries.Text = "Boundaries:";
            // 
            // TxtBound1
            // 
            TxtBound1.Enabled = false;
            TxtBound1.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound1.Location = new Point(174, 158);
            TxtBound1.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound1.Name = "TxtBound1";
            TxtBound1.Size = new Size(55, 25);
            TxtBound1.TabIndex = 17;
            TxtBound1.Value = new decimal(new int[] { 75, 0, 0, 0 });
            TxtBound1.ValueChanged += TxtBound1_ValueChanged;
            // 
            // TxtBound2
            // 
            TxtBound2.Enabled = false;
            TxtBound2.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound2.Location = new Point(234, 158);
            TxtBound2.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound2.Name = "TxtBound2";
            TxtBound2.Size = new Size(55, 25);
            TxtBound2.TabIndex = 18;
            TxtBound2.Value = new decimal(new int[] { 150, 0, 0, 0 });
            TxtBound2.ValueChanged += TxtBound2_ValueChanged;
            // 
            // TxtBound3
            // 
            TxtBound3.Enabled = false;
            TxtBound3.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBound3.Location = new Point(293, 158);
            TxtBound3.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            TxtBound3.Name = "TxtBound3";
            TxtBound3.Size = new Size(55, 25);
            TxtBound3.TabIndex = 19;
            TxtBound3.Value = new decimal(new int[] { 225, 0, 0, 0 });
            TxtBound3.ValueChanged += TxtBound3_ValueChanged;
            // 
            // TxtSerialBaud
            // 
            TxtSerialBaud.Enabled = false;
            TxtSerialBaud.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtSerialBaud.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            TxtSerialBaud.Location = new Point(201, 127);
            TxtSerialBaud.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            TxtSerialBaud.Name = "TxtSerialBaud";
            TxtSerialBaud.Size = new Size(147, 25);
            TxtSerialBaud.TabIndex = 20;
            TxtSerialBaud.Value = new decimal(new int[] { 921600, 0, 0, 0 });
            TxtSerialBaud.ValueChanged += TxtSerialBaud_ValueChanged;
            // 
            // TxtNumLeds
            // 
            TxtNumLeds.Enabled = false;
            TxtNumLeds.Font = new Font("Consolas", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtNumLeds.Location = new Point(201, 36);
            TxtNumLeds.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            TxtNumLeds.Name = "TxtNumLeds";
            TxtNumLeds.Size = new Size(147, 25);
            TxtNumLeds.TabIndex = 21;
            TxtNumLeds.Value = new decimal(new int[] { 300, 0, 0, 0 });
            TxtNumLeds.ValueChanged += TxtNumLeds_ValueChanged;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ChkCustomizeConfiguration);
            groupBox1.Controls.Add(LblControllerType);
            groupBox1.Controls.Add(RadPS4);
            groupBox1.Controls.Add(LblTotalLeds);
            groupBox1.Controls.Add(RadPS3);
            groupBox1.Controls.Add(TxtNumLeds);
            groupBox1.Controls.Add(LblMacAddress);
            groupBox1.Controls.Add(TxtSerialBaud);
            groupBox1.Controls.Add(TxtMacAddress);
            groupBox1.Controls.Add(TxtBound3);
            groupBox1.Controls.Add(LblSerialBaud);
            groupBox1.Controls.Add(TxtBound2);
            groupBox1.Controls.Add(LblBoundaries);
            groupBox1.Controls.Add(TxtBound1);
            groupBox1.Location = new Point(29, 136);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(368, 201);
            groupBox1.TabIndex = 23;
            groupBox1.TabStop = false;
            // 
            // LblControllerType
            // 
            LblControllerType.AutoSize = true;
            LblControllerType.Enabled = false;
            LblControllerType.Location = new Point(40, 69);
            LblControllerType.Name = "LblControllerType";
            LblControllerType.Size = new Size(91, 15);
            LblControllerType.TabIndex = 22;
            LblControllerType.Text = "Controller Type:";
            // 
            // RadPS4
            // 
            RadPS4.AutoSize = true;
            RadPS4.Enabled = false;
            RadPS4.Location = new Point(281, 67);
            RadPS4.Name = "RadPS4";
            RadPS4.Size = new Size(44, 19);
            RadPS4.TabIndex = 30;
            RadPS4.Text = "PS4";
            RadPS4.UseVisualStyleBackColor = true;
            // 
            // RadPS3
            // 
            RadPS3.AutoSize = true;
            RadPS3.Checked = true;
            RadPS3.Enabled = false;
            RadPS3.Location = new Point(229, 67);
            RadPS3.Name = "RadPS3";
            RadPS3.Size = new Size(44, 19);
            RadPS3.TabIndex = 29;
            RadPS3.TabStop = true;
            RadPS3.Text = "PS3";
            RadPS3.UseVisualStyleBackColor = true;
            // 
            // LblInstalledVersion
            // 
            LblInstalledVersion.BackColor = SystemColors.ControlDark;
            LblInstalledVersion.BorderStyle = BorderStyle.None;
            LblInstalledVersion.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblInstalledVersion.Location = new Point(615, 67);
            LblInstalledVersion.Name = "LblInstalledVersion";
            LblInstalledVersion.Size = new Size(69, 21);
            LblInstalledVersion.TabIndex = 25;
            LblInstalledVersion.Text = "N/A";
            // 
            // LblLatestRelease
            // 
            LblLatestRelease.BackColor = SystemColors.ControlDark;
            LblLatestRelease.BorderStyle = BorderStyle.None;
            LblLatestRelease.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblLatestRelease.Location = new Point(787, 67);
            LblLatestRelease.Name = "LblLatestRelease";
            LblLatestRelease.Size = new Size(96, 21);
            LblLatestRelease.TabIndex = 26;
            LblLatestRelease.Text = "N/A";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(509, 69);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(106, 17);
            label1.TabIndex = 27;
            label1.Text = "Current Installed:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(683, 69);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(101, 17);
            label2.TabIndex = 28;
            label2.Text = "Latest Available:";
            // 
            // ChkClearMemory
            // 
            ChkClearMemory.AutoSize = true;
            ChkClearMemory.Location = new Point(615, 329);
            ChkClearMemory.Name = "ChkClearMemory";
            ChkClearMemory.Size = new Size(119, 19);
            ChkClearMemory.TabIndex = 29;
            ChkClearMemory.Text = "Clear High Score?";
            ChkClearMemory.UseVisualStyleBackColor = true;
            ChkClearMemory.CheckedChanged += ChkClearMemory_CheckedChanged;
            // 
            // LblUpdateAlert
            // 
            LblUpdateAlert.BackColor = SystemColors.ControlDark;
            LblUpdateAlert.BorderStyle = BorderStyle.None;
            LblUpdateAlert.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LblUpdateAlert.Location = new Point(466, 88);
            LblUpdateAlert.Name = "LblUpdateAlert";
            LblUpdateAlert.ReadOnly = true;
            LblUpdateAlert.ScrollBars = RichTextBoxScrollBars.None;
            LblUpdateAlert.Size = new Size(432, 21);
            LblUpdateAlert.TabIndex = 30;
            LblUpdateAlert.Text = "";
            // 
            // LumenLabInstallerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(944, 566);
            Controls.Add(LblUpdateAlert);
            Controls.Add(ChkClearMemory);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(LblLatestRelease);
            Controls.Add(LblInstalledVersion);
            Controls.Add(groupBox1);
            Controls.Add(BtnSync);
            Controls.Add(DgvGitHubReleases);
            Controls.Add(outputBox);
            Controls.Add(pictureBox1);
            Controls.Add(BtnFlashFirmware);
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
            ((System.ComponentModel.ISupportInitialize)DgvGitHubReleases).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TxtBound1).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound2).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtBound3).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtSerialBaud).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtNumLeds).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnFlashFirmware;
        private PictureBox pictureBox1;
        private TextBox outputBox;
        private DataGridView DgvGitHubReleases;
        private Button BtnSync;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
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
        private ContextMenuStrip contextMenuStrip1;
        private GroupBox groupBox1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem toggleDebugWindowToolStripMenuItem;
        private RichTextBox LblInstalledVersion;
        private RichTextBox LblLatestRelease;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem LoadControllerSettingsToolStripMenuItem;
        private Label label1;
        private Label label2;
        private RadioButton RadPS3;
        private RadioButton RadPS4;
        private Label LblControllerType;
        private CheckBox ChkClearMemory;
        private RichTextBox LblUpdateAlert;
        private ToolStripMenuItem SaveControllerSettingsToolStripMenuItem;
    }
}
