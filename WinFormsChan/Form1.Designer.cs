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
            btnPlayToTom = new Button();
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
            // btnPlayToTom
            // 
            btnPlayToTom.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPlayToTom.BackColor = Color.Transparent;
            btnPlayToTom.BackgroundImage = Properties.Resources.btn_Play;
            btnPlayToTom.BackgroundImageLayout = ImageLayout.Zoom;
            btnPlayToTom.Cursor = Cursors.Hand;
            btnPlayToTom.FlatAppearance.BorderSize = 0;
            btnPlayToTom.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnPlayToTom.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnPlayToTom.FlatStyle = FlatStyle.Flat;
            btnPlayToTom.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            btnPlayToTom.ForeColor = Color.FloralWhite;
            btnPlayToTom.Location = new Point(781, 497);
            btnPlayToTom.Name = "btnPlayToTom";
            btnPlayToTom.Size = new Size(446, 154);
            btnPlayToTom.TabIndex = 5;
            btnPlayToTom.UseCompatibleTextRendering = true;
            btnPlayToTom.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1262, 673);
            Controls.Add(btnPlayChan);
            Controls.Add(btnPlayToTom);
            DoubleBuffered = true;
            ForeColor = SystemColors.ControlText;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Chắn Sân Đình";
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlayChan;
        private Button btnPlayToTom;
    }
}
