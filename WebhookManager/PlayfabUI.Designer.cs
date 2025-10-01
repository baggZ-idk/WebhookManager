namespace Tool
{
    partial class PlayfabUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PlayfabUI));
            Spam = new Button();
            TitleID = new TextBox();
            SuspendLayout();
            // 
            // Spam
            // 
            Spam.BackColor = Color.FromArgb(64, 64, 64);
            Spam.Cursor = Cursors.Hand;
            Spam.FlatAppearance.BorderSize = 0;
            Spam.FlatStyle = FlatStyle.Flat;
            Spam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Spam.ForeColor = Color.White;
            Spam.Location = new Point(7, 38);
            Spam.Name = "Spam";
            Spam.Size = new Size(365, 61);
            Spam.TabIndex = 6;
            Spam.Text = "Spam";
            Spam.UseVisualStyleBackColor = false;
            // 
            // TitleID
            // 
            TitleID.BackColor = Color.FromArgb(64, 64, 64);
            TitleID.BorderStyle = BorderStyle.None;
            TitleID.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleID.ForeColor = Color.White;
            TitleID.Location = new Point(12, 12);
            TitleID.Name = "TitleID";
            TitleID.Size = new Size(360, 20);
            TitleID.TabIndex = 4;
            TitleID.Text = "Title ID";
            // 
            // PlayfabUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(380, 107);
            Controls.Add(Spam);
            Controls.Add(TitleID);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PlayfabUI";
            Text = "baggZ Tool | Playfab Spammer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Button Spam;
        public TextBox TitleID;
    }
}