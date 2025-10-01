using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tool
{
    public partial class MainUI : Form
    {
        public MainUI()
        {
            InitializeComponent();
        }

        private void MainUI_Load(object sender, EventArgs e)
        {

        }

        private void Webhook_Click(object sender, EventArgs e)
        {
            WebhookUI WebhookForm = new WebhookUI();
            Tool.Webhook.Init(WebhookForm);
        }

        private void Playfab_Click(object sender, EventArgs e)
        {
            PlayfabUI PlayfabForm = new PlayfabUI();
            Tool.Playfab.Init(PlayfabForm);
        }
    }
}
