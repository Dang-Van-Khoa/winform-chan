using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace WinFormsChan
{
    public partial class Form1 : Form
    {
        string gameExePath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "ChanSanDinh", "chansd", "chansd.exe"
);
        Process gameProcess = null;
        List<string> failedDownloads = new List<string>();
        public Form1()
        {
            InitializeComponent();
            CheckVersion();
        }
        private void CheckVersion()
        {
            //ShowChan();
            CheckUpdate();
            //AddListenerClickChangeGame();
        }

        //private void AddListenerClickChangeGame()
        //{
        //    btnTabChan.Click += (s, e) => ShowChan();
        //    btnTabToTom.Click += (s, e) => ShowToTom();
        //}

        //private void ShowToTom()
        //{
        //    BackgroundImage = Properties.Resources.bg_TT;

        //    btnPlayToTom.Show();
        //    btnPlayChan.Hide();

        //    btnTabToTom.FlatAppearance.BorderSize = 3;
        //    btnTabChan.FlatAppearance.BorderSize = 0;
        //}

        //private void ShowChan()
        //{
        //    BackgroundImage = Properties.Resources.bg;

        //    btnPlayChan.Show();
        //    btnPlayToTom.Hide();

        //    btnTabToTom.FlatAppearance.BorderSize = 0;
        //    btnTabChan.FlatAppearance.BorderSize = 3;
        //}

        void StartUpdate_Handle(object sender, EventArgs e)
        {
            StartUpdate();
        }
        private void AddListenerClickPlayGame()
        {
            btnPlayChan.Enabled = true;
            btnPlayChan.BackgroundImage = Properties.Resources.btn_Play;
            btnPlayChan.Text = "";
            btnPlayChan.Click -= StartUpdate_Handle;
            btnPlayChan.Click += (s, e) => StartGame();
        }
        private void StartGame()
        {
            string exeName = "chansd"; // Không cần .exe ở đây
            if (File.Exists(gameExePath))
            {
                // Kiểm tra nếu tiến trình đã chạy
                var runningProcesses = Process.GetProcessesByName(exeName);
                if (runningProcesses.Length > 0)
                {
                    MessageBox.Show("Game đang chạy.");
                    return;
                }
                
                Process.Start(gameExePath);
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Không tìm thấy game.");
            }
        }
        string configUrl = "https://avt.chansdonline.com/chanunity/standalone/config/WindowConfigData.json";
        static string manifestFilename = "manifest.json";
        static string persistentPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ChanSanDinh");
        string localManifestPath = Path.Combine(persistentPath, "chansd", manifestFilename);
        private List<StandaloneInfo> filesToDownload = new List<StandaloneInfo>();
        string baseUrl = "";
        BuildStandalone build = new BuildStandalone();
        BuildStandalone oldManifest = new BuildStandalone();
        private async void CheckUpdate()
        {
            btnPlayChan.BackgroundImage = Properties.Resources.btn_Loading;
            btnPlayChan.Text = "Đang kiểm\ntra bản cập nhật...";

            StandaloneConfig config = await RetryDownload<StandaloneConfig>(configUrl);
            if (config == null || config.url.Count == 0)
            {
                MessageBox.Show("Không thể tải config.");
                btnPlayChan.Text = "Lỗi cập nhật";
                btnPlayChan.Enabled = true;
                ReDownload();
                return;
            }

            Random rnd = new Random();
            string selectedUrl = config.url[rnd.Next(0, config.url.Count)];
            baseUrl = $"{selectedUrl}/{config.version}/";
            string manifestUrl = baseUrl + manifestFilename;

            build = await RetryDownload<BuildStandalone>(manifestUrl);
            if (build == null || build.standaloneInfo.Count == 0)
            {
                MessageBox.Show("Không thể tải manifest.");
                btnPlayChan.Text = "Lỗi manifest";
                btnPlayChan.Enabled = true;
                ReDownload();
                return;
            }

            oldManifest = File.Exists(localManifestPath)
                ? JsonConvert.DeserializeObject<BuildStandalone>(File.ReadAllText(localManifestPath))
                : new BuildStandalone();

            filesToDownload = build.standaloneInfo.Where(f => f.IsNeedDownload(persistentPath)).ToList();

            if(filesToDownload.Count > 0)
            {
                btnPlayChan.BackgroundImage = Properties.Resources.btn_Update;
                btnPlayChan.Text = $"";
                btnPlayChan.Click += StartUpdate_Handle;
            }
            else
            {
                AddListenerClickPlayGame();
            }
        }
        private async void StartUpdate()
        {
            long totalBytes = filesToDownload.Sum(f => f.len);
            double totalMB = totalBytes / (1024.0 * 1024.0);
            long downloaded = 0;

            btnPlayChan.BackgroundImage = Properties.Resources.btn_Loading;
            btnPlayChan.Text = $"Đang tải...\n0 MB / {totalMB:F1} MB";

            failedDownloads.Clear();

            foreach (var file in filesToDownload)
            {
                string fullPath = Path.Combine(persistentPath, file.savePath);
                string url = baseUrl + Path.GetFileName(file.savePath);
                string dir = Path.GetDirectoryName(fullPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                bool success = await DownloadFileWithProgress(url, fullPath, file.len, (downloadedFile) =>
                {
                    long currentTotal = downloaded + downloadedFile;
                    double currentMB = currentTotal / (1024.0 * 1024.0);
                    

                    btnPlayChan.Invoke(() =>
                    {
                        btnPlayChan.Text = $"Đang tải...\n{currentMB:F1} MB / {totalMB:F1} MB";
                    });
                });
                if (!success)
                {
                    failedDownloads.Add(file.savePath);
                }
                else
                {
                    downloaded += file.len;
                }
            }

            // Xoá file cũ không còn trong manifest mới
            var newPaths = new HashSet<string>(build.standaloneInfo.Select(f => f.savePath));
            foreach (var old in oldManifest.standaloneInfo)
            {
                if (!newPaths.Contains(old.savePath))
                {
                    string full = Path.Combine(persistentPath, old.savePath);
                    if (File.Exists(full)) File.Delete(full);
                }
            }


            //MessageBox.Show("Cập nhật hoàn tất!");
            if (failedDownloads.Count > 0)
            {
                ReDownload();
            }
            else
            {
                // Ghi manifest mới
                btnPlayChan.Text = "Đang cài đặt\nbản vá...";
                File.WriteAllText(localManifestPath, JsonConvert.SerializeObject(build, Newtonsoft.Json.Formatting.Indented));
                ExtractZipFiles(filesToDownload.Select(f => Path.Combine(persistentPath, f.savePath)).ToArray(), AddListenerClickPlayGame);
            }
        }

        public static void ExtractZipFiles(string[] zipFilePaths, Action playGame)
        {
            if (zipFilePaths == null || zipFilePaths.Length == 0)
            {
                MessageBox.Show("Danh sách file zip rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (string zipPath in zipFilePaths)
            {
                try
                {
                    if (!File.Exists(zipPath))
                    {
                        MessageBox.Show($"Không tìm thấy file zip: {zipPath}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    string zipFolder = Path.GetDirectoryName(zipPath);
                    string extractTo = Path.Combine(zipFolder); // Thư mục đích

                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(extractTo))
                        Directory.CreateDirectory(extractTo);

                    using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            string fullPath = Path.Combine(extractTo, entry.FullName);

                            // Nếu là thư mục
                            if (string.IsNullOrEmpty(entry.Name))
                            {
                                Directory.CreateDirectory(fullPath);
                                continue;
                            }

                            // Đảm bảo thư mục cha tồn tại
                            string parentDir = Path.GetDirectoryName(fullPath);
                            if (!Directory.Exists(parentDir))
                                Directory.CreateDirectory(parentDir);

                            // Ghi đè nếu tồn tại
                            entry.ExtractToFile(fullPath, overwrite: true);
                        }
                    }

                    //MessageBox.Show($"✅ Đã giải nén:\n{zipPath} → {extractTo}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Lỗi khi giải nén {zipPath}:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            playGame?.Invoke();
        }
        async void ReDownload()
        {
            var result = MessageBox.Show("Một số file tải lỗi. Bạn có muốn thử lại?", "Tải lỗi", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                failedDownloads.Clear();
                await Task.Run(() => CheckUpdate());
            }
        }
        private async Task<bool> DownloadFileWithProgress(string url, string fullPath, long expectedLength, Action<long> onProgress)
        {
            try
            {
                using var httpClient = new HttpClient(HttpClientHandlerWithDecompression());
                using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                response.EnsureSuccessStatusCode();

                long totalBytes = response.Content.Headers.ContentLength ?? expectedLength;
                long downloaded = 0;

                using var stream = await response.Content.ReadAsStreamAsync();
                using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
                byte[] buffer = new byte[8192];
                int bytesRead;
                while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await fs.WriteAsync(buffer, 0, bytesRead);
                    downloaded += bytesRead;

                    onProgress?.Invoke(downloaded);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static HttpClientHandler HttpClientHandlerWithDecompression()
        {
            return new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
        }

        private async Task<T> RetryDownload<T>(string url, int maxRetries = 3)
        {
            using var httpClient = new HttpClient();
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    string json = await httpClient.GetStringAsync(url);
                    return JsonConvert.DeserializeObject<T>(json);
                }
                catch
                {
                    await Task.Delay(1000);
                }
            }

            return default;
        }
    }
}
   

public class StandaloneConfig
{
    public string version { get; set; }
    public List<string> url { get; set; }
}

public class StandaloneInfo
{
    public string savePath { get; set; }
    public long len { get; set; }
    public string hash { get; set; }

    public bool IsNeedDownload(string rootPath)
    {
        string path = Path.Combine(rootPath, savePath);
        if (!File.Exists(path)) return true;

        using var fs = File.OpenRead(path);
        return fs.Length != len || GetCRC32Hash(fs) != hash;
    }
    private static readonly CRC32 crc32 = new CRC32();
    public static string GetCRC32Hash(Stream input)
    {
        var data = crc32.ComputeHash(input);
        return ToHash(data);
    }
    static string ToHash(byte[] data)
    {
        var sb = new StringBuilder();
        foreach (var t in data)
            sb.Append(t.ToString("x2"));
        return sb.ToString();
    }
}

public class BuildStandalone
{
    public List<StandaloneInfo> standaloneInfo = new List<StandaloneInfo>();
}

sealed class CRC32 : HashAlgorithm
{
    private const UInt32 DefaultPolynomial = 0xedb88320u;
    private const UInt32 DefaultSeed = 0xffffffffu;

    static UInt32[] _defaultTable;

    readonly UInt32 _seed;
    readonly UInt32[] _table;
    UInt32 _hash;

    public CRC32()
        : this(DefaultPolynomial, DefaultSeed)
    {
    }

    public CRC32(UInt32 polynomial, UInt32 seed)
    {
        if (!BitConverter.IsLittleEndian)
            throw new PlatformNotSupportedException("Not supported on Big Endian processors");

        _table = InitializeTable(polynomial);
        this._seed = _hash = seed;
    }

    public override void Initialize()
    {
        _hash = _seed;
    }

    protected override void HashCore(byte[] array, int ibStart, int cbSize)
    {
        _hash = CalculateHash(_table, _hash, array, ibStart, cbSize);
    }

    protected override byte[] HashFinal()
    {
        var hashBuffer = UInt32ToBigEndianBytes(~_hash);
        HashValue = hashBuffer;
        return hashBuffer;
    }

    public override int HashSize
    {
        get { return 32; }
    }

    public static UInt32 Compute(byte[] buffer)
    {
        return Compute(DefaultSeed, buffer);
    }

    public static UInt32 Compute(UInt32 seed, byte[] buffer)
    {
        return Compute(DefaultPolynomial, seed, buffer);
    }

    public static UInt32 Compute(UInt32 polynomial, UInt32 seed, byte[] buffer)
    {
        return ~CalculateHash(InitializeTable(polynomial), seed, buffer, 0, buffer.Length);
    }

    static UInt32[] InitializeTable(UInt32 polynomial)
    {
        if (polynomial == DefaultPolynomial && _defaultTable != null)
            return _defaultTable;

        var createTable = new UInt32[256];
        for (var i = 0; i < 256; i++)
        {
            var entry = (UInt32)i;
            for (var j = 0; j < 8; j++)
                if ((entry & 1) == 1)
                    entry = (entry >> 1) ^ polynomial;
                else
                    entry >>= 1;
            createTable[i] = entry;
        }

        if (polynomial == DefaultPolynomial)
            _defaultTable = createTable;

        return createTable;
    }

    static UInt32 CalculateHash(UInt32[] table, UInt32 seed, IList<byte> buffer, int start, int size)
    {
        var hash = seed;
        for (var i = start; i < start + size; i++)
            hash = (hash >> 8) ^ table[buffer[i] ^ hash & 0xff];
        return hash;
    }

    static byte[] UInt32ToBigEndianBytes(UInt32 uint32)
    {
        var result = BitConverter.GetBytes(uint32);

        if (BitConverter.IsLittleEndian)
            Array.Reverse(result);

        return result;
    }
}
