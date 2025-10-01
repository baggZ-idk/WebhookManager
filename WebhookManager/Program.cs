using System.Text;
using System.Text.Json;
using System.Reflection;

namespace Tool
{
    // 67 mango mustard diddyblud mason labubu phonk dubai chocolate ong
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var form = new MainUI();
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Tool.icon.ico"))
            {
                if (stream != null)
                {
                    form.Icon = new Icon(stream);
                }
            }
            Application.Run(form);
        }
    }
}
