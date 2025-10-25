namespace SteamStatusManager
{
    partial class SteamStatusManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SteamStatusManager));
            BtnClose = new Button();
            SuspendLayout();
            // 
            // BtnClose
            // 
            BtnClose.AccessibleName = "BtnClose";
            BtnClose.BackColor = Color.FromArgb(20, 20, 26);
            BtnClose.Cursor = Cursors.Hand;
            BtnClose.FlatStyle = FlatStyle.Flat;
            BtnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnClose.Location = new Point(62, 0);
            BtnClose.Margin = new Padding(0);
            BtnClose.MaximumSize = new Size(25, 25);
            BtnClose.Name = "BtnClose";
            BtnClose.Size = new Size(25, 25);
            BtnClose.TabIndex = 1;
            BtnClose.Text = "X";
            BtnClose.UseVisualStyleBackColor = false;
            BtnClose.Click += BtnClose_Click;
            // 
            // SteamStatusManager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 16, 20);
            ClientSize = new Size(148, 178);
            Controls.Add(BtnClose);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SteamStatusManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Steam Status Manager";
            MouseDown += SteamStatusManager_MouseDown;
            ResumeLayout(false);
        }

        #endregion
        private Button BtnClose;
    }
}
