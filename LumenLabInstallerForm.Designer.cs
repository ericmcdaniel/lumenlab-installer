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
            LblAvailableVersion = new Label();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            txtCurrentVersion = new RichTextBox();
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
            outputBox.Location = new Point(0, 247);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.ScrollBars = ScrollBars.Both;
            outputBox.Size = new Size(784, 214);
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
            // LblAvailableVersion
            // 
            LblAvailableVersion.AutoSize = true;
            LblAvailableVersion.Location = new Point(200, 131);
            LblAvailableVersion.Name = "LblAvailableVersion";
            LblAvailableVersion.Size = new Size(99, 15);
            LblAvailableVersion.TabIndex = 6;
            LblAvailableVersion.Text = "Available Version:";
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
            // txtCurrentVersion
            // 
            txtCurrentVersion.BackColor = SystemColors.ControlDark;
            txtCurrentVersion.BorderStyle = BorderStyle.None;
            txtCurrentVersion.Location = new Point(33, 131);
            txtCurrentVersion.Name = "txtCurrentVersion";
            txtCurrentVersion.ReadOnly = true;
            txtCurrentVersion.ScrollBars = RichTextBoxScrollBars.None;
            txtCurrentVersion.Size = new Size(169, 25);
            txtCurrentVersion.TabIndex = 8;
            txtCurrentVersion.TabStop = false;
            txtCurrentVersion.Text = "Current Version: ";
            // 
            // LumenLabInstallerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(784, 461);
            Controls.Add(txtCurrentVersion);
            Controls.Add(LblAvailableVersion);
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
        private Label LblAvailableVersion;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private RichTextBox txtCurrentVersion;
    }
}
