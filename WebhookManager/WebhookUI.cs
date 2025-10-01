using System.Reflection;

namespace Tool
{
    public partial class WebhookUI : Form
    {
        public WebhookUI()
        {
            InitializeComponent();

            var assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream("Tool.icon.ico"))
            {
                if (stream != null)
                {
                    Icon = new Icon(stream);
                }
            }
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WebhookUI));
            URL = new TextBox();
            Message = new RichTextBox();
            Spam = new Button();
            Send = new Button();
            Delete = new Button();
            SuspendLayout();
            // 
            // URL
            // 
            URL.BackColor = Color.FromArgb(64, 64, 64);
            URL.BorderStyle = BorderStyle.None;
            URL.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            URL.ForeColor = Color.White;
            URL.Location = new Point(12, 12);
            URL.Name = "URL";
            URL.Size = new Size(500, 20);
            URL.TabIndex = 0;
            URL.Text = "Webhook";
            // 
            // Message
            // 
            Message.AccessibleName = "";
            Message.BackColor = Color.FromArgb(64, 64, 64);
            Message.BorderStyle = BorderStyle.None;
            Message.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Message.ForeColor = Color.White;
            Message.Location = new Point(12, 45);
            Message.MaxLength = 2000;
            Message.Name = "Message";
            Message.Size = new Size(251, 143);
            Message.TabIndex = 1;
            Message.Text = "Message";
            // 
            // Spam
            // 
            Spam.BackColor = Color.FromArgb(64, 64, 64);
            Spam.Cursor = Cursors.Hand;
            Spam.FlatAppearance.BorderSize = 0;
            Spam.FlatStyle = FlatStyle.Flat;
            Spam.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Spam.ForeColor = Color.White;
            Spam.Location = new Point(269, 112);
            Spam.Name = "Spam";
            Spam.Size = new Size(244, 76);
            Spam.TabIndex = 2;
            Spam.Text = "Spam";
            Spam.UseVisualStyleBackColor = false;
            // 
            // Send
            // 
            Send.BackColor = Color.FromArgb(64, 64, 64);
            Send.FlatAppearance.BorderSize = 0;
            Send.FlatStyle = FlatStyle.Flat;
            Send.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Send.Location = new Point(269, 45);
            Send.Name = "Send";
            Send.Size = new Size(119, 61);
            Send.TabIndex = 3;
            Send.Text = "Send";
            Send.UseVisualStyleBackColor = false;
            // 
            // Delete
            // 
            Delete.BackColor = Color.FromArgb(64, 64, 64);
            Delete.Cursor = Cursors.Hand;
            Delete.FlatAppearance.BorderSize = 0;
            Delete.FlatStyle = FlatStyle.Flat;
            Delete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delete.ForeColor = Color.White;
            Delete.Location = new Point(394, 45);
            Delete.Name = "Delete";
            Delete.Size = new Size(119, 61);
            Delete.TabIndex = 4;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            // 
            // WebhookUI
            // 
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(522, 200);
            Controls.Add(Delete);
            Controls.Add(Send);
            Controls.Add(Spam);
            Controls.Add(Message);
            Controls.Add(URL);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "WebhookUI";
            Text = "baggZ Tool | Webhook Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public TextBox URL;
        public RichTextBox Message;
        public Button Spam;
        public Button Send;
        public Button Delete;
    }
}
