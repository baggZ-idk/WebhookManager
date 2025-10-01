namespace Tool
{
    partial class MainUI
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainUI));
            Label = new Label();
            Webhook = new Button();
            panel1 = new Panel();
            Playfab = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label.ForeColor = Color.White;
            Label.Location = new Point(284, 31);
            Label.Name = "Label";
            Label.Size = new Size(219, 50);
            Label.TabIndex = 0;
            Label.Text = "baggZ Tool";
            Label.TextAlign = ContentAlignment.TopCenter;
            // 
            // Webhook
            // 
            Webhook.BackColor = Color.FromArgb(64, 64, 64);
            Webhook.Cursor = Cursors.Hand;
            Webhook.FlatAppearance.BorderSize = 0;
            Webhook.FlatStyle = FlatStyle.Flat;
            Webhook.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Webhook.ForeColor = Color.White;
            Webhook.Location = new Point(11, 14);
            Webhook.Name = "Webhook";
            Webhook.RightToLeft = RightToLeft.No;
            Webhook.Size = new Size(149, 65);
            Webhook.TabIndex = 1;
            Webhook.Text = "Webhook Manager";
            Webhook.UseVisualStyleBackColor = false;
            Webhook.Click += Webhook_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(Playfab);
            panel1.Controls.Add(Webhook);
            panel1.Location = new Point(237, 172);
            panel1.Name = "panel1";
            panel1.Size = new Size(327, 92);
            panel1.TabIndex = 2;
            // 
            // Playfab
            // 
            Playfab.BackColor = Color.FromArgb(64, 64, 64);
            Playfab.Cursor = Cursors.Hand;
            Playfab.FlatAppearance.BorderSize = 0;
            Playfab.FlatStyle = FlatStyle.Flat;
            Playfab.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Playfab.ForeColor = Color.White;
            Playfab.Location = new Point(166, 14);
            Playfab.Name = "Playfab";
            Playfab.RightToLeft = RightToLeft.No;
            Playfab.Size = new Size(149, 65);
            Playfab.TabIndex = 2;
            Playfab.Text = "PlayFab Spammer";
            Playfab.UseVisualStyleBackColor = false;
            Playfab.Click += Playfab_Click;
            // 
            // MainUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(Label);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainUI";
            Text = "baggZ Tool";
            Load += MainUI_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label;
        private Panel panel1;
        public Button Webhook;
        public Button Playfab;
    }
}