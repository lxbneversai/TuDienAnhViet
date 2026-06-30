using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GiaoDienChinh
{
    public partial class DichTuDien : Form
    {
        private string _audioUrl = "";

        private const string UNSPLASH_KEY = "oFAQo7iq0zoNuE6J79peoAzvm5spbeLIwf--LXc__go";
        private static readonly HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };

        private bool isFavoriteSelected = false;
        private string word;
        private string phonetic;
        private string meaning;
        private string typeDTB;
        private string brief_defDTB;
        private string brief_defDTB_quiz;
        public DichTuDien(string tu)
        {
            InitializeComponent();
            word = tu;
            lblTieuDe.Text = word;
            this.DoubleBuffered = true;
            LoadData();
            CheckIfWordIsFavorite(word);
            EnableDoubleBuffer(panel1);
            EnableDoubleBuffer(flpMeaning);
            if (!Properties.Settings.Default.Favorite)
            {
                btnFavorite.Visible = false;
            }
        }
        private void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }
        private void LoadCheDo()
        {
            if (Properties.Settings.Default.DarkMode)
            {
                panel1.BackgroundImage = Properties.Resources.Screenshot_2025_12_22_134610;
            }
        }
        private async void LoadData()
        {
            try
            {
                // Lấy dữ liệu từ API dictionary (chỉ cần phonetic và audio)
                string audioUrl = await GetWordAudioAsync(word);

                // Lấy ảnh từ API Unsplash
                string imageUrl = await GetImageAsync(word);
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    picImage.Load(imageUrl);
                }

                // Nếu audio từ dictionary rỗng, fallback sang Google TTS
                _audioUrl = string.IsNullOrWhiteSpace(audioUrl)
                    ? $"https://translate.google.com/translate_tts?ie=UTF-8&q={Uri.EscapeDataString(word)}&tl=en&client=tw-ob"
                    : audioUrl;

                btnSpeak.Enabled = true; // bật nút phát audio
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
                btnSpeak.Enabled = false;
            }
        }




        Label CreateLabel(string text, Font font, Color color, int indent = 0)
        {
            return new Label
            {
                AutoSize = true,
                MaximumSize = new Size(flpMeaning.Width - 30 - indent, 0),
                Text = text,
                Font = font,
                ForeColor = color,
                Margin = new Padding(10 + indent, 4, 10, 4)
            };
        }

        private async Task LoadPhonetic()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/tudien?word=eq.{word}&select=phonetic";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "username": }
                    if (data.Count > 0 && data[0]["phonetic"] != null && data[0]["phonetic"].Type != JTokenType.Null)
                    {
                        phonetic = (string)data[0]["phonetic"];
                    }
                }
            }
        }
        private async Task LoadMeaning()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/tudien?word=eq.{word}&select=meaning";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "username": }
                    if (data.Count > 0 && data[0]["meaning"] != null && data[0]["meaning"].Type != JTokenType.Null)
                    {
                        meaning = (string)data[0]["meaning"];
                    }
                }
            }
        }
        private void AddMeaningLabels(string meaningText)
        {
            bool isFirstPartOfSpeech = true;
            bool isFirstBriefMean2 = true;
            bool isSecondPartOfSpeech = false;
            bool isFirstBriefMean = true;
            bool isEnd = false;
            // chia thành từng dòng
            string[] lines = meaningText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            if (Properties.Settings.Default.DarkMode)
            {
                foreach (var line in lines)
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("*")) // loại từ
                    {
                        string CurrentPartOfSpeech = trimmed.Substring(1).Trim();
                        if (isFirstPartOfSpeech)
                        {
                            typeDTB = CurrentPartOfSpeech;
                            isFirstPartOfSpeech = false;
                            isSecondPartOfSpeech = true;
                        }
                        else if (isSecondPartOfSpeech)
                        {
                            isSecondPartOfSpeech = false;
                        }
                        flpMeaning.Controls.Add(
                             CreateLabel(trimmed.Substring(1).Trim(),
                                         new Font("Segoe UI", 16, FontStyle.Bold),
                                         Color.White)
                        );
                    }
                    else if (trimmed.StartsWith("-")) // nghĩa bình thường
                    {
                        string CurrentBriefMean = trimmed.Substring(1).Trim();
                        if (isFirstBriefMean && isSecondPartOfSpeech)
                        {
                            if (isEnd)
                            {
                                brief_defDTB += " - ";
                            }
                            else isEnd = true;
                            brief_defDTB += CurrentBriefMean;
                        }
                        if (isFirstBriefMean2)
                        {
                            brief_defDTB_quiz = trimmed.Substring(1).Trim();
                            isFirstBriefMean2 = false;
                        }
                        flpMeaning.Controls.Add(
                            CreateLabel("- " + trimmed.Substring(1).Trim(),
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.White)
                        );
                    }

                    else if (trimmed.StartsWith("=")) // ví dụ
                    {
                        if (isFirstBriefMean) isFirstBriefMean = false;
                        if (isEnd) isEnd = false;
                        string text = trimmed.Substring(1).Trim(); // bỏ dấu '='
                        int plusIndex = text.IndexOf('+');

                        if (plusIndex >= 0)
                        {
                            // Phần trước dấu + → màu xanh
                            string engPart = text.Substring(0, plusIndex).Trim();
                            flpMeaning.Controls.Add(
                                CreateLabel(engPart,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.CornflowerBlue)
                            );

                            // Phần sau dấu + → màu đen
                            string vnPart = text.Substring(plusIndex + 1).Trim();
                            flpMeaning.Controls.Add(
                                CreateLabel("- " + vnPart,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.White)
                            );
                        }
                        else
                        {
                            // Không có dấu +, toàn dòng màu xanh
                            flpMeaning.Controls.Add(
                                CreateLabel(text,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.CornflowerBlue)
                            );
                        }
                    }

                    else if (trimmed.StartsWith("!")) // đặc biệt
                    {
                        flpMeaning.Controls.Add(
                            CreateLabel(trimmed.Substring(1).Trim(),
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.MediumPurple)
                        );
                    }

                    else // dòng bình thường khác
                    {
                        flpMeaning.Controls.Add(
                            CreateLabel(trimmed,
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.White)
                        );
                    }
                }
            }
            else
            {
                foreach (var line in lines)
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("*")) // loại từ
                    {
                        string CurrentPartOfSpeech = trimmed.Substring(1).Trim();
                        if (isFirstPartOfSpeech)
                        {
                            typeDTB = CurrentPartOfSpeech;
                            isFirstPartOfSpeech = false;
                            isSecondPartOfSpeech = true;
                        }
                        else if (isSecondPartOfSpeech)
                        {
                            isSecondPartOfSpeech = false;
                        }
                        flpMeaning.Controls.Add(
                             CreateLabel(trimmed.Substring(1).Trim(),
                                         new Font("Segoe UI", 16, FontStyle.Bold),
                                         Color.Black)
                        );
                    }
                    else if (trimmed.StartsWith("-")) // nghĩa bình thường
                    {
                        string CurrentBriefMean = trimmed.Substring(1).Trim();
                        if (isFirstBriefMean && isSecondPartOfSpeech)
                        {
                            if (isEnd)
                            {
                                brief_defDTB += " - ";
                            }
                            else isEnd = true;
                            brief_defDTB += CurrentBriefMean;
                        }
                        if (isFirstBriefMean2)
                        {
                            brief_defDTB_quiz = trimmed.Substring(1).Trim();
                            isFirstBriefMean2 = false;
                        }
                        flpMeaning.Controls.Add(
                            CreateLabel("- " + trimmed.Substring(1).Trim(),
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.Black)
                        );
                    }

                    else if (trimmed.StartsWith("=")) // ví dụ
                    {
                        if (isFirstBriefMean) isFirstBriefMean = false;
                        if (isEnd) isEnd = false;
                        string text = trimmed.Substring(1).Trim(); // bỏ dấu '='
                        int plusIndex = text.IndexOf('+');

                        if (plusIndex >= 0)
                        {
                            // Phần trước dấu + → màu xanh
                            string engPart = text.Substring(0, plusIndex).Trim();
                            flpMeaning.Controls.Add(
                                CreateLabel(engPart,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.Blue)
                            );

                            // Phần sau dấu + → màu đen
                            string vnPart = text.Substring(plusIndex + 1).Trim();
                            flpMeaning.Controls.Add(
                                CreateLabel("- " + vnPart,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.Black)
                            );
                        }
                        else
                        {
                            // Không có dấu +, toàn dòng màu xanh
                            flpMeaning.Controls.Add(
                                CreateLabel(text,
                                            new Font("Segoe UI", 16, FontStyle.Regular),
                                            Color.Blue)
                            );
                        }
                    }

                    else if (trimmed.StartsWith("!")) // đặc biệt
                    {
                        flpMeaning.Controls.Add(
                            CreateLabel(trimmed.Substring(1).Trim(),
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.Purple)
                        );
                    }

                    else // dòng bình thường khác
                    {
                        flpMeaning.Controls.Add(
                            CreateLabel(trimmed,
                                        new Font("Segoe UI", 16, FontStyle.Regular),
                                        Color.Black)
                        );
                    }
                }
            }
                
            int totalHeight = 0;
            foreach (Control ctrl in flpMeaning.Controls)
                totalHeight += ctrl.Height + ctrl.Margin.Top + ctrl.Margin.Bottom;
            flpMeaning.Height = totalHeight + 500;

        }








        private async void DichTuDien_Load(object sender, EventArgs e)
        {
            await LoadPhonetic();
            await LoadMeaning();
            LoadCheDo();
            if (Properties.Settings.Default.DarkMode)
            {
                flpWord.Controls.Add(CreateLabel(word, new Font("Segoe UI", 16, FontStyle.Bold), Color.White));
            }
            else
            {
                flpWord.Controls.Add(CreateLabel(word, new Font("Segoe UI", 16, FontStyle.Bold), Color.Black));
            }
            flpWord.Controls.Add(btnFavorite);
            flpPhonetic.Controls.Add(btnSpeak);
            if (Properties.Settings.Default.DarkMode)
            {
                flpPhonetic.Controls.Add(CreateLabel(phonetic, new Font("Segoe UI", 16, FontStyle.Regular), Color.White));
            }
            else
            {
                flpPhonetic.Controls.Add(CreateLabel(phonetic, new Font("Segoe UI", 16, FontStyle.Regular), Color.Black));
            }
            
            flpMeaning.FlowDirection = FlowDirection.TopDown;
            AddMeaningLabels(meaning);
            await PushToLichSuTraTu(word, typeDTB, brief_defDTB, brief_defDTB_quiz);
        }

        private async Task PushToLichSuTraTu(string word, string partOfSpeech, string VietnameseMeaning, string ViMeanQuiz)
        {
            if (!Properties.Settings.Default.History)
            {
                return;
            }
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            long userId = Properties.Settings.Default.UserID;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                try
                {
                    //Check xem người dùng có từng tra từ này chưa
                    string checkUrl = $"rest/v1/lichsutratu?user_id=eq.{userId}&word=eq.{Uri.EscapeDataString(word)}&select=id";
                    HttpResponseMessage checkResponse = await client.GetAsync(checkUrl);

                    if (checkResponse.IsSuccessStatusCode)
                    {
                        string responseContent = await checkResponse.Content.ReadAsStringAsync();

                        // Check xem có tồn tại bản tra
                        if (!string.IsNullOrWhiteSpace(responseContent) && responseContent != "[]")
                        {
                            // Có tồn tại thì thay đổi thời gian
                            var updateItem = new
                            {
                                timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                            };

                            string updateJson = JsonConvert.SerializeObject(updateItem);
                            StringContent updateContent = new StringContent(updateJson, Encoding.UTF8, "application/json");

                            string updateUrl = $"rest/v1/lichsutratu?user_id=eq.{userId}&word=eq.{Uri.EscapeDataString(word)}";
                            HttpResponseMessage updateResponse = await client.PatchAsync(updateUrl, updateContent);

                            if (!updateResponse.IsSuccessStatusCode)
                            {
                                string error = await updateResponse.Content.ReadAsStringAsync();
                                Console.WriteLine($"Update failed: {error}");
                            }
                        }
                        else
                        {
                            //Không tồn tại - thêm mới
                            var historyItem = new
                            {
                                user_id = userId,
                                word = word,
                                type = partOfSpeech,
                                brief_definition = VietnameseMeaning,
                                brief_definition_quiz = ViMeanQuiz,
                                timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                            };

                            string jsonData = JsonConvert.SerializeObject(historyItem);
                            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                            HttpResponseMessage insertResponse = await client.PostAsync("rest/v1/lichsutratu", content);

                            if (!insertResponse.IsSuccessStatusCode)
                            {
                                string error = await insertResponse.Content.ReadAsStringAsync();
                                Console.WriteLine($"Insert failed: {error}");
                            }
                        }
                    }
                    else
                    {
                        //Kiểm tra thất bại - thêm mới
                        Console.WriteLine($"Check query failed, attempting insert...");

                        var historyItem = new
                        {
                            user_id = userId,
                            word = word,
                            type = partOfSpeech,
                            brief_definition = VietnameseMeaning,
                            brief_definition_quiz = ViMeanQuiz,
                            timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                        };

                        string jsonData = JsonConvert.SerializeObject(historyItem);
                        StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                        HttpResponseMessage insertResponse = await client.PostAsync("rest/v1/lichsutratu", content);

                        if (!insertResponse.IsSuccessStatusCode)
                        {
                            string error = await insertResponse.Content.ReadAsStringAsync();
                            Console.WriteLine($"Insert failed: {error}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!this.IsDisposed && this.Visible)
                    {
                        MessageBox.Show($"Lỗi kết nối: {ex.Message}");
                    }
                    else
                    {
                        Console.WriteLine($"Database error (form closed): {ex.Message}");
                    }
                }
            }
        }
        private async Task CheckIfWordIsFavorite(string word)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                long userID = Properties.Settings.Default.UserID;

                if (userID <= 0)
                {
                    isFavoriteSelected = false;
                    return;
                }

                string url = $"rest/v1/tuyeuthich?user_id=eq.{userID}&word=eq.{Uri.EscapeDataString(word)}&select=id";
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JArray data = JArray.Parse(json);
                        isFavoriteSelected = data.Count > 0;
                        btnFavorite.Invalidate();
                    }

                }
                catch (Exception)
                {
                    MessageBox.Show("error");
                    isFavoriteSelected = false;
                }
            }
        }
        private async Task<string> GetWordAudioAsync(string word)
        {
            string dictUrl = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
            try
            {
                string json = await httpClient.GetStringAsync(dictUrl);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement[0];

                if (root.TryGetProperty("phonetic", out var phonetic))
                {
                    foreach (var ph in phonetic.EnumerateArray())
                    {
                        if (ph.TryGetProperty("audio", out var phAudio))
                        {
                            string audioUrl = phAudio.GetString();
                            if (!string.IsNullOrEmpty(audioUrl))
                                return audioUrl; // Trả về audio đầu tiên tìm được
                        }
                    }
                }
                return ""; // Nếu không có audio
            }
            catch
            {
                return ""; // Nếu từ không tồn tại hoặc lỗi
            }
        }

        private async Task<string> GetImageAsync(string word)
        {
            try
            {
                string url = $"https://api.unsplash.com/photos/random?query={word}&client_id={UNSPLASH_KEY}";
                string json = await httpClient.GetStringAsync(url);
                var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("urls").GetProperty("small").GetString();
            }
            catch
            {
                return "";
            }
        }
        private void pcSpeak_Click(object sender, EventArgs e)
        {
            double speed = GetPlaybackRateFromSettings();
            PlayAudioWithSpeed(_audioUrl, speed);
        }
        private void PlayAudioWithSpeed(string audioUrl, double speed)
        {
            if (string.IsNullOrEmpty(audioUrl))
            {
                return;
            }
            try
            {
                wmPlayer.Ctlcontrols.stop();
                wmPlayer.URL = audioUrl;
                wmPlayer.settings.rate = speed;
                wmPlayer.settings.volume = 100;
                wmPlayer.Ctlcontrols.play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phát âm: " + ex.Message);
            }
        }
        private async Task InsertFavorite(string word, string partOfSpeech, string VietnameseMeaning)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            long userId = Properties.Settings.Default.UserID;
            if (userId <= 0)
            {
                MessageBox.Show("Bạn chưa đăng nhập nên không thêm vào từ yêu thích được nha!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("apikey", apiKey);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var favoriteItem = new
            {
                user_id = userId,
                word = word,
                type = partOfSpeech,
                brief_definition = VietnameseMeaning,
                created_at = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            string json = JsonConvert.SerializeObject(favoriteItem);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("rest/v1/tuyeuthich", content);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Lỗi thêm yêu thích: " + error);
            }
        }
        private async Task DeleteFavorite(string word)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            long userId = Properties.Settings.Default.UserID;

            using HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("apikey", apiKey);
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            string url =
                $"rest/v1/tuyeuthich?user_id=eq.{userId}&word=eq.{Uri.EscapeDataString(word)}";

            HttpResponseMessage response = await client.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Lỗi xóa yêu thích: " + error);
            }
        }
        private async void picSaveFavorite_Click(object sender, EventArgs e)
        {
            if (!isFavoriteSelected)
            {
                if (typeDTB != "N/A")
                {
                    await InsertFavorite(word, typeDTB, brief_defDTB);
                    isFavoriteSelected = true;
                }
            }
            else
            {
                await DeleteFavorite(word);
                isFavoriteSelected = false;
            }
            long userID = Properties.Settings.Default.UserID;
            if (userID > 0) btnFavorite.Invalidate();
        }

        private void picSaveFavorite_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnFavorite_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float centerX = btnFavorite.Width / 2.1f;
            float centerY = btnFavorite.Height / 2f;
            float outerRadius = btnFavorite.Width * 0.45f;
            float innerRadius = btnFavorite.Width * 0.2f;
            PointF[] starPoints = GetStarPoints(centerX, centerY, outerRadius, innerRadius);
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddPolygon(starPoints);

                if (isFavoriteSelected)
                {
                    using (Brush brush = new SolidBrush(Color.Gold))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(Color.Orange, 3))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }
        private PointF[] GetStarPoints(float x, float y, float outerRadius, float innerRadius)
        {
            PointF[] points = new PointF[10];
            double angle = Math.PI / 5;

            for (int i = 0; i < 10; i++)
            {
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                points[i] = new PointF(
                    x + r * (float)Math.Sin(i * angle),
                    y - r * (float)Math.Cos(i * angle)
                );
            }
            return points;
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;
        }
        private void pnlTieuDe_Paint(object sender, PaintEventArgs e)
        {
            int w = pnlTieuDe.Width;
            int h = pnlTieuDe.Height;

            Rectangle rect = new Rectangle(0, 0, w, h);
            LinearGradientBrush brush = new LinearGradientBrush
            (
                rect,
                ColorTranslator.FromHtml("#0A1A3A"), // màu trên (tối hơn)
                ColorTranslator.FromHtml("#0F4C75"), // màu dưới (xanh tối)
                LinearGradientMode.Vertical
            );

            e.Graphics.FillRectangle(brush, rect);
        }

        private void btnLeft_MouseEnter(object sender, EventArgs e)
        {
            btnLeft.FillColor = ColorTranslator.FromHtml("#C62828");
            btnLeft.Image = Properties.Resources.left__2_;
        }

        private void btnLeft_MouseLeave(object sender, EventArgs e)
        {
            btnLeft.FillColor = Color.Transparent;
        }

        private string InsertLineBreaksEveryNWords(string text, int n)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            var words = text.Split(' ');
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i]);
                if ((i + 1) % n == 0)
                    sb.AppendLine();
                else
                    sb.Append(" ");
            }

            return sb.ToString().TrimEnd();
        }
        private double GetPlaybackRateFromSettings()
        {
            if (Properties.Settings.Default.FastPlaybackMode)
            {
                return 1.5;
            }
            else
            {
                return 1.0;
            }
        }

        
    }
}
