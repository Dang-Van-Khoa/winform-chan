namespace WinFormsChan
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnPlayChan = new Button();
            frameLeft = new PictureBox();
            btnTabChan = new Button();
            logo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)frameLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            SuspendLayout();
            // 
            // btnPlayChan
            // 
            btnPlayChan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPlayChan.BackColor = Color.Transparent;
            btnPlayChan.BackgroundImage = Properties.Resources.btn_Loading;
            btnPlayChan.BackgroundImageLayout = ImageLayout.Zoom;
            btnPlayChan.Cursor = Cursors.Hand;
            btnPlayChan.FlatAppearance.BorderSize = 0;
            btnPlayChan.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnPlayChan.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnPlayChan.FlatStyle = FlatStyle.Flat;
            btnPlayChan.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            btnPlayChan.ForeColor = Color.FloralWhite;
            btnPlayChan.Location = new Point(781, 497);
            btnPlayChan.Name = "btnPlayChan";
            btnPlayChan.Size = new Size(446, 154);
            btnPlayChan.TabIndex = 0;
            btnPlayChan.Text = "Đang kiểm\ntra bản cập nhật...";
            btnPlayChan.UseCompatibleTextRendering = true;
            btnPlayChan.UseVisualStyleBackColor = false;
            // 
            // frameLeft
            // 
            frameLeft.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            frameLeft.BackColor = Color.Transparent;
            frameLeft.BackgroundImage = Properties.Resources.fr_L;
            frameLeft.Enabled = false;
            frameLeft.Location = new Point(0, -2);
            frameLeft.Name = "frameLeft";
            frameLeft.Size = new Size(118, 673);
            frameLeft.TabIndex = 1;
            frameLeft.TabStop = false;
            // 
            // btnTabChan
            // 
            btnTabChan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTabChan.BackColor = Color.Transparent;
            btnTabChan.BackgroundImage = Properties.Resources.icon_app;
            btnTabChan.BackgroundImageLayout = ImageLayout.Zoom;
            btnTabChan.Cursor = Cursors.Hand;
            btnTabChan.FlatAppearance.BorderSize = 0;
            btnTabChan.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnTabChan.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnTabChan.FlatStyle = FlatStyle.Flat;
            btnTabChan.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnTabChan.ForeColor = SystemColors.ButtonHighlight;
            btnTabChan.Location = new Point(12, 457);
            btnTabChan.Name = "btnTabChan";
            btnTabChan.Size = new Size(93, 98);
            btnTabChan.TabIndex = 2;
            btnTabChan.UseVisualStyleBackColor = false;
            // 
            // logo
            // 
            logo.BackColor = Color.Transparent;
            logo.BackgroundImage = Properties.Resources.i_logoSD;
            logo.BackgroundImageLayout = ImageLayout.Zoom;
            logo.Location = new Point(12, 32);
            logo.Name = "logo";
            logo.Size = new Size(93, 108);
            logo.TabIndex = 3;
            logo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1262, 673);
            Controls.Add(logo);
            Controls.Add(btnTabChan);
            Controls.Add(frameLeft);
            Controls.Add(btnPlayChan);
            DoubleBuffered = true;
            ForeColor = SystemColors.ControlText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Chắn Sân Đình";
            ((System.ComponentModel.ISupportInitialize)frameLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlayChan;
        private PictureBox frameLeft;
        private Button btnTabChan;
        private PictureBox logo;
    }
}
