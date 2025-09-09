using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebhookManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var form = new Webhook();
            Manager.Init(form);
            Application.Run(form);
        }
    }

    class Manager
    {
        private static Webhook Page;
        private static bool Spamming = false;

        public static void Init(Webhook form)
        {
            Page = form;

            Page.Send.Click += SendMessage;

            Page.Spam.Click += async (sender, e) =>
            {
                Spamming = !Spamming;

                if (Spamming)
                    Page.Spam.BackColor = Color.FromArgb(64, 0, 0);
                else
                    Page.Spam.BackColor = Color.FromArgb(64, 64, 64);

                while (Spamming)
                {
                    await SendMessageAsync();
                    await Task.Delay(1000); // 1 second between messages
                }
            };
        }

        private static async void SendMessage(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private static async Task SendMessageAsync()
        {
            string webhookUrl = Page.URL.Text;
            string message = Page.Message.Text;

            if (string.IsNullOrWhiteSpace(webhookUrl) || string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show("Please enter a webhook URL and a message");
                Spamming = false;
                return;
            }

            using (HttpClient client = new HttpClient())
            {
                var payloadObj = new { content = message };
                string payload = JsonSerializer.Serialize(payloadObj);
                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(webhookUrl, content);

                if (!response.IsSuccessStatusCode)
                    MessageBox.Show($"Failed: {response.StatusCode}");
            }
        }
    }
}
