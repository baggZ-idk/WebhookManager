using System.Drawing;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tool
{
    class Playfab
    {
        private static PlayfabUI Page;
        private static bool Spamming = false;
        private static readonly HttpClient httpClient = new HttpClient();

        public static void Init(PlayfabUI form)
        {
            Page = form;

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tool.icon.ico"))
            {
                if (stream != null)
                {
                    form.Icon = new Icon(stream);
                }
            }

            form.Show();

            Page.Spam.Click += async (sender, e) =>
            {
                Spamming = !Spamming;
                Page.Spam.BackColor = Spamming ? Color.FromArgb(64, 0, 0) : Color.FromArgb(64, 64, 64);

                while (Spamming)
                {
                    await SpamAsync();
                    await Task.Delay(500);
                }
            };
        }

        private static async Task SpamAsync()
        {
            string TitleID = Page.TitleID.Text;
            string customId = Guid.NewGuid().ToString();

            await LoginWithCustomIdAsync(TitleID, customId);
        }

        public static async Task<bool> LoginWithCustomIdAsync(string titleId, string customId)
        {
            var payload = new
            {
                TitleId = titleId,
                CustomId = customId,
                CreateAccount = true,
                InfoRequestParameters = new
                {
                    GetUserAccountInfo = true
                }
            };

            string url = $"https://{titleId}.playfabapi.com/Client/LoginWithCustomID";
            string json = JsonSerializer.Serialize(payload);



            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            {
                var response = await httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    await Task.Delay(5000);
                    return true;
                }
                else
                {
                    Spamming = false;
                    Page.Spam.BackColor = Color.FromArgb(64, 64, 64);
                    MessageBox.Show("Please enter a valid Title ID");
                    return false;
                }
            }
        }
    }
}
