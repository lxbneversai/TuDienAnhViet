using System.Drawing.Drawing2D;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace GiaoDienChinh
{
    public partial class frmGiaoDien : Form
    {
        public frmGiaoDien()
        {
            InitializeComponent();
            FORM.form = this;
            ID.id = Properties.Settings.Default.UserID;
            if (Properties.Settings.Default.CurrentLanguage == "")
            {
                Properties.Settings.Default.CurrentLanguage = "vi-VN";
                Properties.Settings.Default.Save();
            }
            DoiMau();

        }
        private void DoiMau()
        {
            btnAccountInfo.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnDichVanBan.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnDichHinhAnh.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnLichSuTraTu.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnTuYeuThich.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnOnTap.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnCaiDat.FillColor = ColorTranslator.FromHtml("#207BB7");
            btnCaiDat.FillColor = ColorTranslator.FromHtml("#207BB7");
        }


        private void btnAccountInfo_Click(object sender, EventArgs e)
        {
            if (ID.id == 0)//nếu chưa co tai khoan
            {
                frmThongBaoCCTK thongBao2 = new frmThongBaoCCTK();
                thongBao2.ShowDialog();
            }
            else
            {
                pnlFormCon.Controls.Clear();
                frmAccountInfo accountInfo = new frmAccountInfo();
                accountInfo.TopLevel = false;
                pnlFormCon.Controls.Add(accountInfo);
                accountInfo.Show();
                pnlFormCon.BringToFront();
                pnlFormCon.Visible = true;
            }
        }


        private void frmGiaoDien_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }





        private void btnDichVanBan_Click(object sender, EventArgs e)
        {
            pnlFormCon.Controls.Clear();
            DichVanBan dvb = new DichVanBan();
            dvb.TopLevel = false;
            pnlFormCon.Controls.Add(dvb);
            dvb.Dock = DockStyle.Fill;
            dvb.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private async void LoadAvatar()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}&select=avatar";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "avatar": }
                    if (data.Count > 0 && data[0]["avatar"] != null && data[0]["avatar"].Type != JTokenType.Null)
                    {
                        string hexString = data[0]["avatar"]?.ToString();

                        if (!string.IsNullOrEmpty(hexString))
                        {
                            // Bỏ tiền tố "\x" của Supabase (nếu có)
                            if (hexString.StartsWith("\\x"))
                                hexString = hexString.Substring(2);
                            if (hexString.Length % 2 == 0)
                            {
                                byte[] imageBytes = Enumerable.Range(0, hexString.Length / 2)
                                        .Select(i => Convert.ToByte(hexString.Substring(i * 2, 2), 16))
                                        .ToArray();

                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                {
                                    btnAccountInfo.Image = Image.FromStream(ms);
                                }
                            }
                        }
                        btnAccountInfo.ImageSize = new Size(btnAccountInfo.Width, btnAccountInfo.Height);
                    }
                    else
                    {
                        btnAccountInfo.Image = Properties.Resources.icons8_avatar_30;
                        btnAccountInfo.ImageSize = new Size(btnAccountInfo.Width / 4, btnAccountInfo.Height / 4);
                        btnAccountInfo.BackColor = Color.Transparent;
                    }



                }
            }

        }
        private void LoadNgonNgu()
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "vi-VN")
            {
                lblDichVanBan.Text = "Dịch văn bản";
                lblDichHinhAnh.Text = "Dịch hình ảnh";
                lblLichSuTraTu.Text = "Lịch sử tra từ";
                lblTuYeuThich.Text = "Từ yêu thích";
                lblOnTap.Text = "Ôn tập";
                lblCaiDat.Text = "Cài đặt";
                txtThanhTimKiem.Text = "Tra từ";
            }
            else
            {
                lblDichVanBan.Text = "Translate text";
                lblDichHinhAnh.Text = "Translate image";
                lblLichSuTraTu.Text = "History";
                lblTuYeuThich.Text = "Favorites";
                lblOnTap.Text = "Review";
                lblCaiDat.Text = "Setting";
                txtThanhTimKiem.Text = "Search for a word";
            }
        }


        private void frmGiaoDien_Load(object sender, EventArgs e)
        {
            LoadAvatar();
            LoadNgonNgu();
        }

        private void btnDichHinhAnh_Click(object sender, EventArgs e)
        {
            pnlFormCon.Controls.Clear();
            DichHinhAnh dha = new DichHinhAnh();
            dha.TopLevel = false;
            pnlFormCon.Controls.Add(dha);
            dha.Dock = DockStyle.Fill;
            dha.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private void btnLichSuTraTu_Click(object sender, EventArgs e)
        {
            long userID = Properties.Settings.Default.UserID;
            if (userID <= 0)
            {
                frmThongBaoCCTK thongBao2 = new frmThongBaoCCTK();
                thongBao2.ShowDialog();
            }
            else
            {
                pnlFormCon.Controls.Clear();
                frmLichSuTraTu lstt = new frmLichSuTraTu();
                lstt.TopLevel = false;
                lstt.FormBorderStyle = FormBorderStyle.None;
                lstt.Dock = DockStyle.Fill;
                pnlFormCon.Controls.Add(lstt);
                lstt.Show();
                pnlFormCon.BringToFront();
                pnlFormCon.Visible = true;
            }
        }

        private void btnTuYeuThich_Click(object sender, EventArgs e)
        {
            long userID = Properties.Settings.Default.UserID;
            if (userID <= 0)
            {
                frmThongBaoCCTK thongBao2 = new frmThongBaoCCTK();
                thongBao2.ShowDialog();
            }
            else
            {
                pnlFormCon.Controls.Clear();
                frmTuYeuThich tyt = new frmTuYeuThich();
                tyt.TopLevel = false;
                tyt.FormBorderStyle = FormBorderStyle.None;
                tyt.Dock = DockStyle.Fill;
                pnlFormCon.Controls.Add(tyt);
                tyt.Show();
                pnlFormCon.BringToFront();
                pnlFormCon.Visible = true;
            }
        }

        private void frmGiaoDien_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                ID.id = Properties.Settings.Default.UserID;
                LoadAvatar();
                pnlFormCon.Controls.Clear();
                pnlFormCon.Visible = false;

            }
        }
        public static async Task<bool> KiemTraTu(string word)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                string url = $"rest/v1/tudien?word=eq.{word}";
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);

                    if (data.Count > 0)
                    {
                        return true;
                    }
                }
            }

            return false; // Nếu không có dữ liệu hoặc lỗi => từ không tồn tại
        }

        private async void btnNutTimKiem_Click(object sender, EventArgs e)
        {
            string word = txtThanhTimKiem.Text.Trim().ToLower();

            if (txtThanhTimKiem.Text == "" || txtThanhTimKiem.Text == "Tra từ" || txtThanhTimKiem.Text == "Search for a word")
            {
                return;
            }
            else if (!await KiemTraTu(word))
            {
                MessageBox.Show("Không tìm thấy từ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            pnlFormCon.Controls.Clear();
            DichTuDien f = new DichTuDien(word);
            f.TopLevel = false;
            pnlFormCon.Controls.Add(f);
            f.Dock = DockStyle.Fill;
            f.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
            txtThanhTimKiem.Text = "Tra từ";
            txtThanhTimKiem.ForeColor = Color.Gray;
        }

        private void pnlGiaoDien_Paint(object sender, PaintEventArgs e)
        {
            int w = pnlGiaoDien.Width;
            int h = pnlGiaoDien.Height;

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





        private void pnlFormCon_VisibleChanged(object sender, EventArgs e)
        {
            LoadAvatar();
            LoadNgonNgu();
            this.Invalidate();
        }
        public void LoadFormCon(Form f)
        {
            pnlFormCon.Controls.Clear();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pnlFormCon.Controls.Add(f);
            f.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private void btnOnTap_Click(object sender, EventArgs e)
        {

            long userID = Properties.Settings.Default.UserID;
            if (userID <= 0)
            {
                new frmThongBaoCCTK().ShowDialog();
                return;
            }

            // 1️⃣ Tạo form lịch sử để lấy HistoryList
            frmLichSuTraTu ls = new frmLichSuTraTu();
            ls.Show();       // cần Load để có dữ liệu
            ls.Hide();

            // 2️⃣ Truyền lịch sử sang form trung gian
            frmTrungGianOnTapVaFlashcard trungGian =
                new frmTrungGianOnTapVaFlashcard();

            trungGian.SetHistoryData(ls.HistoryList);

            // 3️⃣ Load form trung gian
            LoadFormCon(trungGian);
        }
        private void txtThanhTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnNutTimKiem.PerformClick();
            }
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            pnlFormCon.Controls.Clear();
            frmCaiDat cd = new frmCaiDat();
            cd.TopLevel = false;
            cd.FormBorderStyle = FormBorderStyle.None;
            cd.Dock = DockStyle.Fill;
            pnlFormCon.Controls.Add(cd);
            cd.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private void txtThanhTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtThanhTimKiem.Text == "Tra từ" || txtThanhTimKiem.Text == "Search for a word")
            {
                txtThanhTimKiem.Text = "";
                txtThanhTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtThanhTimKiem_Leave(object sender, EventArgs e)
        {
            if (txtThanhTimKiem.Text == "")
            {
                LoadNgonNgu();
                txtThanhTimKiem.ForeColor = Color.Gray;
            }
        }

        private void frmGiaoDien_Paint(object sender, PaintEventArgs e)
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