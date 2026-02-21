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
            TxtNumLeds = new TextBox();
            ChkCustomizeConfiguration = new CheckBox();
            LblTotalLeds = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnDownload
            // 
            btnDownload.Cursor = Cursors.Hand;
            btnDownload.FlatStyle = FlatStyle.System;
            btnDownload.ForeColor = SystemColors.ActiveCaptionText;
            btnDownload.Location = new Point(579, 203);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(195, 26);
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
            pictureBox1.Location = new Point(43, 37);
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
            outputBox.Location = new Point(0, 260);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Both;
            outputBox.Size = new Size(784, 201);
            outputBox.TabIndex = 2;
            outputBox.WordWrap = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(379, 37);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(395, 150);
            dataGridView1.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(379, 203);
            button1.Name = "button1";
            button1.Size = new Size(179, 26);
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
            menuStrip1.Size = new Size(784, 24);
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
            // TxtNumLeds
            // 
            TxtNumLeds.BackColor = SystemColors.MenuBar;
            TxtNumLeds.Enabled = false;
            TxtNumLeds.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtNumLeds.Location = new Point(104, 172);
            TxtNumLeds.Name = "TxtNumLeds";
            TxtNumLeds.PlaceholderText = "300";
            TxtNumLeds.Size = new Size(38, 25);
            TxtNumLeds.TabIndex = 10;
            TxtNumLeds.Text = "300";
            // 
            // ChkCustomizeConfiguration
            // 
            ChkCustomizeConfiguration.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ChkCustomizeConfiguration.AutoSize = true;
            ChkCustomizeConfiguration.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ChkCustomizeConfiguration.Location = new Point(93, 130);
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
            LblTotalLeds.Location = new Point(37, 177);
            LblTotalLeds.Name = "LblTotalLeds";
            LblTotalLeds.Size = new Size(64, 15);
            LblTotalLeds.TabIndex = 11;
            LblTotalLeds.Text = "Total LEDs:";
            // 
            // LumenLabInstallerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(784, 461);
            Controls.Add(LblTotalLeds);
            Controls.Add(TxtNumLeds);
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
            Load += LumenLabInstallerForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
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
        private TextBox TxtNumLeds;
        private CheckBox ChkCustomizeConfiguration;
        private Label LblTotalLeds;
    }
}
