using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace WinFormsChan
{
    public partial class Form1 : Form
    {
        string gameExePath = "ChansdWin/Chắn Dân Gian.exe";
        string versionFilePath = "version.txt";
        string remoteVersionUrl = "https://your-cdn.com/version.txt";
        public Form1()
        {
            InitializeComponent();
            CheckVersion();
        }
        private void CheckVersion()
        {
            string currentVersion = File.Exists(versionFilePath) ? File.ReadAllText(versionFilePath) : "0.0";
            string remoteVersion = GetRemoteVersion();

            if (currentVersion != remoteVersion)
            {
                button1.Text = "Cập nhật";
                button1.Click += (s, e) => StartUpdate(remoteVersion);
            }
            else
            {
                button1.Text = "Chơi";
                button1.Click += (s, e) => StartGame();
            }
        }

        private string GetRemoteVersion()
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    return client.DownloadString(remoteVersionUrl).Trim();
                }
            }
            catch
            {
                return "0.0"; // fallback
            }
        }

        private void StartGame()
        {
            if (File.Exists(gameExePath))
            {
                Process.Start(gameExePath);
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Không tìm thấy game.");
            }
        }

        private void StartUpdate(string newVersion)
        {
            // Ví dụ đơn giản: tải 1 zip bundle mới về, ghi đè, rồi cập nhật version.txt
            MessageBox.Show("Cập nhật chưa được hiện thực. Bạn có thể viết thêm logic tại đây.");
        }
    }
}