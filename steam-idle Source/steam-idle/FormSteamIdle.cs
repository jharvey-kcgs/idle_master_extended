using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace steam_idle
{
    public partial class FormSteamIdle : Form
    {
        private readonly long appId;

        public FormSteamIdle(long appid)
        {
            appId = appid;
            InitializeComponent();
            picApp.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private async void FormSteamIdle_Load(object sender, EventArgs e)
        {
            // The banner is only decoration. A missing image must never end this
            // process, because this process is what keeps the game "in-game".
            try
            {
                picApp.Image = await DownloadHeaderAsync(appId);
            }
            catch (Exception)
            {
            }
        }

        private static async Task<Image> DownloadHeaderAsync(long appid)
        {
            using (var client = new WebClient())
            {
                byte[] data;
                try
                {
                    // Address used by older games.
                    data = await client.DownloadDataTaskAsync($"https://cdn.akamai.steamstatic.com/steam/apps/{appid}/header_292x136.jpg");
                }
                catch (WebException)
                {
                    // Newer games keep their art at a hashed path, so ask the store for it.
                    var json = await client.DownloadStringTaskAsync($"https://store.steampowered.com/api/appdetails?appids={appid}&filters=basic");
                    var match = Regex.Match(json, "\"header_image\":\"([^\"]+)\"");
                    if (!match.Success)
                        return null;

                    data = await client.DownloadDataTaskAsync(match.Groups[1].Value.Replace("\\/", "/"));
                }

                // GDI+ needs the stream to stay open for as long as the image is used.
                return Image.FromStream(new MemoryStream(data));
            }
        }
    }
}
