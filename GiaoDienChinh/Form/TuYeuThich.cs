using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    public partial class frmTuYeuThich : Form
    {
        public frmTuYeuThich()
        {
            InitializeComponent();
            EnableDoubleBuffer(flpTYT);
        }

        private void btnThoatTYT_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;
        }



        private void frmTuYeuThich_Load(object sender, EventArgs e)
        {
            btnXoaTB.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnXoaTuDaChon.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "vi-VN")
            {
                lblTuYeuThich.Text = "Từ yêu thích";
                btnXoaTuDaChon.Text = "Xóa từ";
                btnXoaTB.Text = "Xóa toàn bộ";
            }
            else
            {
                lblTuYeuThich.Text = "Favorites";
                btnXoaTuDaChon.Text = "Delete";
                btnXoaTB.Text = "Delete all";
            }

            LoadFavorite();
        }

        string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
        string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
        private async void LoadFavorite()
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                long userID = Properties.Settings.Default.UserID;

                string url = $"rest/v1/tuyeuthich?user_id=eq.{userID}&order=created_at.desc";

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);

                    if (userID > 0)
                    {
                        for (int i = 0; i < data.Count; i++)
                        {
                            JObject user = (JObject)data[i];
                            int userId = (int)user["user_id"];
                            string Word = (string)user["word"];
                            string WordType = (string)user["type"];
                            string Definition = (string)user["brief_definition"];

                            FavoriteWordModel favoriteItem = new FavoriteWordModel
                            {
                                Word = Word,
                                Type = WordType,
                                BriefDefinition = Definition,
                                IsSelectedForDeletion = false
                            };

                            NutTYT favoriteButton = new NutTYT(favoriteItem);
                            favoriteButton.Tag = Word;
                            favoriteButton.Click += (sender, e) =>
                            {
                                NutTYT clickedButton = (NutTYT)sender;
                                string clickedWord = (string)clickedButton.Tag;
                                if (FORM.form is frmGiaoDien mainForm)
                                {
                                    mainForm.LoadFormCon(new GiaoDienChinh.DichTuDien(clickedWord));
                                }
                            };
                            flpTYT.Controls.Add(favoriteButton);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Bạn chưa đăng nhập. Vui lòng đăng nhập để xem từ yêu thích!", "Chức năng bị hạn chế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi kết nối đến server", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private async void btnXoaTB_Click(object sender, EventArgs e)
        {
            long userID = Properties.Settings.Default.UserID;
            if (userID == 0)
            {
                MessageBox.Show("Vui lòng đăng nhập để xóa toàn bộ từ.", "Chức năng bị hạn chế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa toàn bộ từ yêu thích không?", "Xác nhận Xóa Lịch Sử", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.No)
            {
                return;
            }
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    string url = $"rest/v1/tuyeuthich?user_id=eq.{userID}";
                    HttpResponseMessage response = await client.DeleteAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Đã xóa thành công toàn bộ từ yêu thích.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        flpTYT.Controls.Clear();
                        LoadFavorite();
                    }
                    else
                    {
                        string errorContent = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Lỗi khi xóa toàn bộ từ. Vui lòng kiểm tra lại kết nối hoặc khóa API.\nChi tiết lỗi: {errorContent}", "Lỗi Xóa Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi kết nối đến server: {ex.Message}", "Lỗi Kết Nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private async void btnXoaTuDaChon_Click(object sender, EventArgs e)
        {
            long userID = Properties.Settings.Default.UserID;
            if (userID == 0)
            {
                MessageBox.Show("Vui lòng đăng nhập để xóa từ.", "Chức năng bị hạn chế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var itemsToDelete = new List<FavoriteWordModel>();

            foreach (var itemToDelete in flpTYT.Controls)
            {
                if (itemToDelete is NutTYT nutTYTControl)
                {
                    if (nutTYTControl.SelectedForDelete)
                    {
                        itemsToDelete.Add(nutTYTControl.DisplayItem);
                    }
                }
            }
            if (itemsToDelete.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn từ cần xóa.", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa các từ đã chọn không không?", "Xác nhận Xóa Từ Đã Chọn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.No)
            {
                return;
            }
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                    foreach (var item in itemsToDelete)
                    {
                        string url = $"rest/v1/tuyeuthich?word=eq.{item.Word}&user_id=eq.{Properties.Settings.Default.UserID}";

                        HttpResponseMessage response = await client.DeleteAsync(url);

                        if (!response.IsSuccessStatusCode)
                        {
                            MessageBox.Show($"Lỗi khi xóa từ '{item.Word}'");
                        }
                    }

                    MessageBox.Show($"Đã xóa thành công {itemsToDelete.Count} mục.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    flpTYT.Controls.Clear();
                    LoadFavorite();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa mục đã chọn: {ex.Message}");
            }
        }












        //==============================================================
        //ko bị lỗi nhấp nháy
        //==============================================================
        void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }

        private void pnlTYT_Paint(object sender, PaintEventArgs e)
        {
            int w = pnlTYT.Width;
            int h = pnlTYT.Height;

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

        private void flpTYT_Paint(object sender, PaintEventArgs e)
        {
            int w = flpTYT.Width;
            int h = flpTYT.Height;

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
        private void btnThoatTYT_MouseEnter(object sender, EventArgs e)
        {
            btnThoatTYT.FillColor = ColorTranslator.FromHtml("#C62828");
            btnThoatTYT.Image = Properties.Resources.left__2_;
        }

        private void btnTYT_MouseLeave(object sender, EventArgs e)
        {
            btnThoatTYT.FillColor = Color.Transparent;
        }

        private void frmTuYeuThich_Paint(object sender, PaintEventArgs e)
        {
            if (Properties.Settings.Default.DarkMode)
            {
                int w = this.Width;
                int h = this.Height;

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
        }
    }
}
