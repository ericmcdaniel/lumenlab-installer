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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnDownload
            // 
            btnDownload.Cursor = Cursors.Hand;
            btnDownload.FlatStyle = FlatStyle.System;
            btnDownload.ForeColor = SystemColors.ActiveCaptionText;
            btnDownload.Location = new Point(379, 184);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(395, 26);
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
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(277, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // outputBox
            // 
            outputBox.BackColor = SystemColors.GrayText;
            outputBox.BorderStyle = BorderStyle.None;
            outputBox.Cursor = Cursors.IBeam;
            outputBox.Dock = DockStyle.Bottom;
            outputBox.Location = new Point(0, 247);
            outputBox.Multiline = true;
            outputBox.Name = "outputBox";
            outputBox.ReadOnly = true;
            outputBox.Size = new Size(784, 214);
            outputBox.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(379, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(395, 150);
            dataGridView1.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(141, 158);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // LumenLabInstallerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(784, 461);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(outputBox);
            Controls.Add(pictureBox1);
            Controls.Add(btnDownload);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "LumenLabInstallerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LumenLab Installer";
            Load += LumenLabInstallerForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDownload;
        private PictureBox pictureBox1;
        private TextBox outputBox;
        private DataGridView dataGridView1;
        private Button button1;
    }
}
