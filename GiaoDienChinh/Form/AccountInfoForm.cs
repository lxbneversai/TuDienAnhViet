using System.Drawing.Drawing2D;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using MailKit.Net.Smtp;
using MimeKit;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.Logging;
using System.Drawing;
using System.Windows.Media.Animation;
namespace GiaoDienChinh 
{
    public partial class frmAccountInfo : Form
    {
        public frmAccountInfo()
        {
            InitializeComponent();
            txtUsername.MaxLength = 20;
            txtSo1.MaxLength = 1;
            txtSo2.MaxLength = 1;
            txtSo3.MaxLength = 1;
            txtSo4.MaxLength = 1;
            DoiMau();
        }
        private void DoiMau()
        {
            btnDelete.FillColor = ColorTranslator.FromHtml("#8B0000");
            btnDangXuat.FillColor = ColorTranslator.FromHtml("#555555");
            btnSet.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnOk.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnSaveEmail.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnSaveMatKhau.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnSave.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnXoaTaiKhoan.FillColor = ColorTranslator.FromHtml("#8B0000");
            pnlCrop.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlCrop.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlCrop.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlCrop.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            pnlMa.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlMa.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlMa.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlMa.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            lblWrong.ForeColor = ColorTranslator.FromHtml("#C62828");
            pnlEmail.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlEmail.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlEmail.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlEmail.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            lblBaoLoiEmail.ForeColor = ColorTranslator.FromHtml("#C62828");
            pnlChangePassword.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlChangePassword.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlChangePassword.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlChangePassword.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            lblThongBaoMatKhau.ForeColor = ColorTranslator.FromHtml("#C62828");
            pnlChangeUsername.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlChangeUsername.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlChangeUsername.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlChangeUsername.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            lblThongBao.ForeColor = ColorTranslator.FromHtml("#C62828");
            pnlDelete.FillColor = ColorTranslator.FromHtml("#B11226");
            pnlDelete.FillColor2 = ColorTranslator.FromHtml("#C62828");
            pnlDelete.FillColor3 = ColorTranslator.FromHtml("#8E0000");
            pnlDelete.FillColor4 = ColorTranslator.FromHtml("#9A0007");




        }






        //LoadForm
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
                                    btnAvatar.Image = Image.FromStream(ms);
                                    btnAvatar.ImageSize = new Size(btnAvatar.Width, btnAvatar.Height);
                                }
                            }
                        }
                    }
                }
            }
        }
        private async void LoadUsername()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}&select=username";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "username": }
                    if (data.Count > 0 && data[0]["username"] != null && data[0]["username"].Type != JTokenType.Null)
                    {
                        lblUsername.Text = (string)data[0]["username"];
                    }
                }
            }

        }
        private string mk = "";
        private async void LoadPassword()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}&select=password";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "username": }
                    if (data.Count > 0 && data[0]["password"] != null && data[0]["password"].Type != JTokenType.Null)
                    {
                        mk = (string)data[0]["password"];
                        lblPassword.Text = new string('*', mk.Length);
                    }
                }
            }
        }
        private string email = "";
        private async void LoadEmail()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}&select=email";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    //{ "email": }
                    if (data.Count > 0 && data[0]["email"] != null && data[0]["email"].Type != JTokenType.Null)
                    {
                        email = (string)data[0]["email"];
                        int atIndex = email.IndexOf('@');
                        string firstChar = email.Substring(0, 1);          // lấy ký tự đầu
                        string hiddenPart = new string('*', atIndex - 1);  // dấu * cho phần còn lại trước @
                        lblEmail.Text = firstChar + hiddenPart + email.Substring(atIndex);
                    }
                }
            }

        }
        private bool is7day = false;
        private async void LastTime()
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                //xac thuc
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}&select=last_change_username";
                //gui request
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    if (data[0]["last_change_username"] == null || data[0]["last_change_username"].Type == JTokenType.Null || data.Count == 0)
                    {
                        return;
                    }
                    else
                    {
                        DateTime lastChange = DateTime.Parse((string)data[0]["last_change_username"]);
                        //Khi trừ hai DateTime cho nhau, ta được TimeSpan (khoảng thời gian giữa 2 mốc thời gian).
                        //.TotalDays lấy ra tổng số ngày(có thể là số thực, ví dụ: 4.73 nghĩa là 4 ngày 17 tiếng).
                        double daysPassed = (DateTime.Now - lastChange).TotalDays;

                        if (daysPassed >= 7)
                        {
                            return;
                        }
                        else
                        {
                            is7day = true;
                            btnSave.Enabled = false;
                        }
                    }
                }
            }
        }
        private string currentLanguage = Properties.Settings.Default.CurrentLanguage;
        private void LoadNgonNgu()
        {

            if (string.IsNullOrEmpty(currentLanguage))
            {
                currentLanguage = "vi-VN";
            }
            if (currentLanguage == "vi-VN")
            {
                lblTieuDe.Text = "Thông tin tài khoản";
                lblCrop.Text = "Chọn vùng bạn muốn đặt Avatar";
                btnSet.Text = "Đặt làm avatar mới";
                label7.Text = "Chúng tôi sẽ xóa hoàn toàn tài khoản cùng với dữ liệu của bạn. Tài khoản của bạn sau khi xóa thì không thể khôi phục.";
                btnXoaTaiKhoan.Text = "Xóa tài khoản";
                label8.Text = "Vui lòng nhập tên tài khoản của bạn để xác nhận:";
                label5.Text = "Bạn có chắc chắn muốn làm điều này?";
                lblChangePassword.Text = "Đổi mật khẩu";
                btnSaveMatKhau.Text = "Lưu";
                btnSave.Text = "Lưu";
                lblLuuY.Text = "Lưu ý: Bạn chỉ có thể thay đổi tên trong 7 ngày";
                lblDoiTen.Text = "Đổi tên";
                btnSaveEmail.Text = "Tiếp theo";
                lblChangeEmail.Text = "Đổi Email";
                txtEmail.Text = "Địa chỉ Email";
                lblNhapMa.Text = "Nhập mã xác thực";
                lblWrong.Text = "Sai mã xác thực!";
                lblKtra.Text = "Kiểm tra mã xác thực tại email của bạn";
                lblTenNguoiDung.Text = "Tên người dùng:";
                lblMatKhau.Text = "Mật khẩu:";
                lblDiaChiEmail.Text = "Địa chỉ Email:";
                btnDangXuat.Text = "Đăng xuất";
                btnDelete.Text = "Xóa tài khoản";
                label4.Text = "    Vùng nguy hiểm";
            }
            else
            {
                lblTieuDe.Text = "Account Information";
                lblCrop.Text = "Select the area you want to set as your avatar";
                btnSet.Text = "Set as new avatar";

                label7.Text = "We will permanently delete your account and all associated data. Once deleted, your account cannot be recovered.";

                btnXoaTaiKhoan.Text = "Delete Account";
                label8.Text = "Please enter your username to confirm:";
                label5.Text = "Are you sure you want to do this?";

                lblChangePassword.Text = "Change Password";
                btnSaveMatKhau.Text = "Save";
                btnSave.Text = "Save";

                lblLuuY.Text = "Note: You can only change your name once every 7 days";
                lblDoiTen.Text = "Change Name";

                btnSaveEmail.Text = "Next";
                lblChangeEmail.Text = "Change Email";
                txtEmail.Text = "Email Address";

                lblNhapMa.Text = "Enter verification code";
                lblWrong.Text = "Invalid verification code!";
                lblKtra.Text = "Check the verification code sent to your email";

                lblTenNguoiDung.Text = "Username:";
                lblMatKhau.Text = "Password:";
                lblDiaChiEmail.Text = "Email Address:";

                btnDangXuat.Text = "Log Out";
                btnDelete.Text = "Delete Account";

                label4.Text = "    Danger Zone";

            }
        }
        private void LoadCheDo()
        {
            if (Properties.Settings.Default.DarkMode)
            {
                lblTenNguoiDung.ForeColor = Color.White;
                lblUsername.ForeColor = Color.White;
                lblPassword.ForeColor = Color.White;
                lblMatKhau.ForeColor = Color.White;
                lblDiaChiEmail.ForeColor = Color.White;
                lblEmail.ForeColor = Color.White;
                btnEditEmail.Image = Properties.Resources.edit__2_;
                btnEditPassword.Image = Properties.Resources.edit__2_;
                btnEditUsername.Image = Properties.Resources.edit__2_;
                panel1.BackColor = Color.White;
            }
        }
        private void frmAccountInfo_Load(object sender, EventArgs e)
        {
            LoadAvatar();
            LoadUsername();
            LoadPassword();
            LoadEmail();
            LastTime();
            LoadNgonNgu();
            LoadCheDo();
        }














        //Avatar
        private Rectangle crop;
        private void btnAvatar_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlMa);
            animation.Hide(pnlEmail);
            animation.Hide(pnlChangePassword);
            animation.Hide(pnlChangeUsername);
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "*.jpg;*.jpeg;*.png|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                animation.Show(pnlCrop);
                picAvt.Image = Image.FromFile(ofd.FileName);
                picAvt.SizeMode = PictureBoxSizeMode.Zoom;
                crop = new Rectangle(200, 0, btnAvatar.Width - 45, btnAvatar.Height - 45);
                this.AcceptButton = btnSet;
            }
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;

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
        private void btnCloseCrop_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlCrop);
        }
        private void btnCloseCrop_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseCrop.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseCrop_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseCrop.FillColor = Color.Transparent;
        }
        private void picAvt_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawImage(picAvt.Image, 0, 0, picAvt.Width, picAvt.Height);
            using (Pen p = new Pen(Color.White))
            {
                e.Graphics.DrawEllipse(p, crop);
            }
            using (Brush b = new SolidBrush(Color.FromArgb(100, Color.Black)))
            {
                Region r = new Region(picAvt.ClientRectangle);
                GraphicsPath gp = new GraphicsPath();
                gp.AddEllipse(crop);
                r.Exclude(gp);
                e.Graphics.FillRegion(b, r);
            }
        }
        private bool dragging = false;
        private Point dragStart;
        private void picAvt_MouseDown(object sender, MouseEventArgs e)
        {
            if (crop.Contains(e.X, e.Y))
            {
                dragging = true;
                dragStart = e.Location;
            }
        }
        private void picAvt_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                int dx = e.X - dragStart.X;
                if (crop.X + dx < 0 || crop.X + dx > btnAvatar.Width + 12)
                {
                    return;
                }
                crop.Offset(dx, 0);
                dragStart = e.Location;
                picAvt.Invalidate();
            }
        }
        private void picAvt_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
        private Image CropCircle(Image source, Rectangle rect)
        {
            Bitmap bmp = new Bitmap(rect.Width, rect.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(0, 0, rect.Width, rect.Height);
                    g.SetClip(gp);
                    g.DrawImage(source, -rect.X, -rect.Y);
                }
            }
            return bmp;
        }
        private Image Resized(Image source, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(source, 0, 0, width, height);
            }
            return bmp;
        }

        private async void btnSet_Click(object sender, EventArgs e)
        {
            Image newImage = Resized(picAvt.Image, picAvt.Width, picAvt.Height);
            btnAvatar.Image = CropCircle(newImage, crop);
            byte[] imageBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                btnAvatar.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                imageBytes = ms.ToArray();
            }
            string hexString = "\\x" + BitConverter.ToString(imageBytes).Replace("-", "");
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                client.DefaultRequestHeaders.Add("Prefer", "return=minimal");

                var updateData = new
                {
                    avatar = hexString,
                };
                string jsonBody = JsonConvert.SerializeObject(updateData);
                StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                string url = $"rest/v1/taikhoan?id=eq.{ID.id}";
                HttpResponseMessage response = await client.PatchAsync(url, content);
            }
            animation.Hide(pnlCrop);
        }









        //Change Username

        private void btnEditUsername_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlMa);
            animation.Hide(pnlEmail);
            animation.Hide(pnlChangePassword);
            animation.Hide(pnlCrop);
            animation.Show(pnlChangeUsername);
            txtUsername.Text = lblUsername.Text;
            if (is7day)
            {
                return;
            }
            this.AcceptButton = btnSave;
        }

        private void btnCloseUsername_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlChangeUsername);
            lblThongBao.Visible = false;
        }
        private void btnCloseUsername_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseUsername.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseUsername_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseUsername.FillColor = Color.Transparent;
        }
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            if (is7day)
            {
                return;
            }
            lblSoTu.Text = $"{txtUsername.Text.Length}/20";
            if (txtUsername.Text.Length < 3)
            {
                if (currentLanguage == "vi-VN")
                {
                    lblThongBao.Text = "Tên phải có ít nhất 3 ký tự";
                }
                else
                {
                    lblThongBao.Text = "The name must be at least 3 characters long";
                }

                lblThongBao.Visible = true;
                btnSave.Enabled = false;
            }
            else
            {
                lblThongBao.Visible = false;
                btnSave.Enabled = true;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                client.DefaultRequestHeaders.Add("Prefer", "return=minimal");
                string url = $"rest/v1/taikhoan?username=eq.{txtUsername.Text}&id=neq.{ID.id}";
                HttpResponseMessage response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);
                    if (data.Count > 0)
                    {
                        if (currentLanguage == "vi-VN")
                        {
                            lblThongBao.Text = "Tên người dùng đã tồn tại";
                        }
                        else
                        {
                            lblThongBao.Text = "Username already exists";
                        }


                        lblThongBao.Visible = true;
                        return;
                    }
                    else
                    {
                        var updateData = new
                        {
                            username = txtUsername.Text,
                            last_change_username = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        };
                        string jsonBody = JsonConvert.SerializeObject(updateData);
                        StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                        string url2 = $"rest/v1/taikhoan?id=eq.{ID.id}";
                        HttpResponseMessage response2 = await client.PatchAsync(url2, content);
                    }
                }
            }
            LastTime();
            animation.Hide(pnlChangeUsername);
            lblUsername.Text = txtUsername.Text;
        }






        //Change password

        private void btnEditPassword_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlMa);
            animation.Hide(pnlEmail);
            animation.Hide(pnlChangeUsername);
            animation.Hide(pnlCrop);
            animation.Show(pnlChangePassword);
            txtCurrentPassword.getText = "";
            txtNewPassword.getText = "";
            txtConfirmPassword.getText = "";
            this.AcceptButton = btnSaveMatKhau;
        }
        private void btnCloseChangePassword_Click(Object sender, EventArgs e)
        {
            animation.Hide(pnlChangePassword);
            lblThongBaoMatKhau.Text = "";
        }
        private void btnCloseChangePassword_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseChangePassword.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseChangePassword_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseChangePassword.FillColor = Color.Transparent;
        }
        private async void btnSaveMatKhau_Click(object sender, EventArgs e)
        {
            if (txtCurrentPassword.getText != mk)
            {
                if (currentLanguage == "vi-VN")
                {
                    lblThongBaoMatKhau.Text = "Mật khẩu hiện tại của bạn sai!";
                }
                else
                {
                    lblThongBaoMatKhau.Text = "Your current password is incorrect!";
                }


            }
            else if (txtNewPassword.getLength < 8 || txtNewPassword.getLength > 20)
            {
                if (currentLanguage == "vi-VN")
                {
                    lblThongBaoMatKhau.Text = "Mật khẩu phải từ 8-20 ký tự!";

                }
                else
                {
                    lblThongBaoMatKhau.Text = "Password must be 8–20 characters long!";
                }

            }
            else if (txtConfirmPassword.getText != txtNewPassword.getText)
            {
                if (currentLanguage == "vi-VN")
                {
                    lblThongBaoMatKhau.Text = "Mật khẩu không trùng khớp!";
                }
                else
                {
                    lblThongBaoMatKhau.Text = "Password must be 8–20 characters long!";
                }
            }
            else
            {
                string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
                string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    client.DefaultRequestHeaders.Add("Prefer", "return=minimal"); // hoặc "return=representation" nếu muốn xem dữ liệu trả về
                    var updatePassword = new
                    {
                        password = txtNewPassword.getText,
                    };
                    string jsonBody = JsonConvert.SerializeObject(updatePassword);
                    StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Gọi PATCH để cập nhật password cho user có id = getID.ID
                    string url = $"rest/v1/taikhoan?id=eq.{ID.id}";
                    HttpResponseMessage response = await client.PatchAsync(url, content);//patchasync la cap nhat
                }
                animation.Hide(pnlChangePassword);
                mk = txtNewPassword.getText;
                lblPassword.Text = new string('*', mk.Length);
            }
        }




        //Change email

        private void btnEditEmail_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlMa);
            animation.Hide(pnlChangeUsername);
            animation.Hide(pnlChangePassword);
            animation.Hide(pnlCrop);
            animation.Show(pnlEmail);
            LoadNgonNgu();
            txtEmail.ForeColor = Color.Gray;
            this.AcceptButton = btnSaveEmail;
        }
        private void btnCloseEmail_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlEmail);
            lblBaoLoiEmail.Text = "";
        }
        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Địa chỉ Email" || txtEmail.Text == "Email Address")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }
        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                LoadNgonNgu();
                txtEmail.ForeColor = Color.Gray;
            }
        }
        private void btnCloseEmail_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseEmail.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseEmail_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseEmail.FillColor = Color.Transparent;
        }
        private string code;
        private async void btnSaveEmail_Click(Object sender, EventArgs e)
        {
            if (txtEmail.Text == "" || txtEmail.Text == "Địa chỉ Email" || txtEmail.Text == "Email Address")
            {
                if (currentLanguage == "vi-VN")
                {
                    lblBaoLoiEmail.Text = "Chưa nhập Email!";
                }
                else
                {
                    lblBaoLoiEmail.Text = "Please enter your email address!";
                }

            }
            else if (!IsValidEmail(txtEmail.Text))
            {
                if (currentLanguage == "vi-VN")
                {
                    lblBaoLoiEmail.Text = "Email không hợp lệ!";
                }
                else
                {
                    lblBaoLoiEmail.Text = "Invalid email address!";

                }
            }
            else
            {
                string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
                string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    string url = $"rest/v1/taikhoan?email=eq.{txtEmail.Text}";
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JArray data = JArray.Parse(json);
                        if (data.Count > 0)
                        {
                            if (currentLanguage == "vi-VN")
                            {
                                lblBaoLoiEmail.Text = "Email đã tồn tại";
                            }
                            else
                            {
                                lblBaoLoiEmail.Text = "Email already exists";
                            }
                        }
                        else
                        {
                            Random rand = new Random();
                            code = rand.Next(1000, 9999).ToString();
                            SendCode(txtEmail.Text, code);

                            animation.Hide(pnlEmail);
                            animation.Show(pnlMa);
                            lblWrong.Visible = false;
                            this.AcceptButton = btnOk;
                        }
                    }
                }
            }
        }
        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }
        private void SendCode(string email, string code)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Từ điển Anh-Việt", "baoluongxuan@gmail.com"));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = "Mã xác thực email";

            message.Body = new TextPart("plain")
            {
                Text = $"Mã xác thực của bạn: {code}"
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("baoluongxuan@gmail.com", "imjbmuiokoauonpp");
                client.Send(message);
                client.Disconnect(true);
            }
        }
        private void btnCloseMa_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlMa);
            lblWrong.Visible = false;
            txtSo1.Text = "";
            txtSo2.Text = "";
            txtSo3.Text = "";
            txtSo4.Text = "";
        }
        private void btnCloseMa_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseMa.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseMa_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseMa.FillColor = Color.Transparent;
        }
        private async void btnOk_Click(object sender, EventArgs e)
        {
            string tmp = txtSo1.Text + txtSo2.Text + txtSo3.Text + txtSo4.Text;
            if (tmp == code)
            {
                string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
                string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    client.DefaultRequestHeaders.Add("Prefer", "return=minimal"); // hoặc "return=representation" nếu muốn xem dữ liệu trả về

                    var updateEmail = new
                    {
                        email = txtEmail.Text,
                    };
                    string jsonBody = JsonConvert.SerializeObject(updateEmail);
                    StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Gọi PATCH để cập nhật email cho user có id = getID.ID
                    string url = $"rest/v1/taikhoan?id=eq.{ID.id}";
                    HttpResponseMessage response = await client.PatchAsync(url, content);
                }
                animation.Hide(pnlMa);
                int atIndex = txtEmail.Text.IndexOf('@');
                string firstChar = txtEmail.Text.Substring(0, 1);          // lấy ký tự đầu
                string hiddenPart = new string('*', atIndex - 1);  // dấu * cho phần còn lại trước @
                lblEmail.Text = firstChar + hiddenPart + txtEmail.Text.Substring(atIndex);
                txtSo1.Text = "";
                txtSo2.Text = "";
                txtSo3.Text = "";
                txtSo4.Text = "";
            }
            else
            {
                lblWrong.Visible = true;
            }
        }

        private void txtSo1_TextChanged(object sender, EventArgs e)
        {
            if (txtSo1.Text != "" && txtSo2.Text != "" && txtSo3.Text != "" && txtSo4.Text != "")
            {
                btnOk.Enabled = true;
            }
            else
            {
                btnOk.Enabled = false;
            }
        }


        private void txtSo1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
        private void txtSo1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                this.SelectNextControl((Control)sender, true, true, true, true);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left)
            {
                this.SelectNextControl((Control)sender, false, true, true, true);
                e.Handled = true;
            }
        }






        //Xoa tai khoan

        private void btnDelete_Click(object sender, EventArgs e)
        {
            animation.Show(pnlDelete);
            this.AcceptButton = btnXoaTaiKhoan;
        }



        private async void btnXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                client.DefaultRequestHeaders.Add("Prefer", "return=minimal");

                string url = $"rest/v1/taikhoan?id=eq.{ID.id}";

                HttpResponseMessage response = await client.DeleteAsync(url);
                Properties.Settings.Default.DaDangNhap = false;
                Properties.Settings.Default.Save();
                Properties.Settings.Default.UserID = 0;
                Properties.Settings.Default.Save();
                if (currentLanguage == "vi-VN")
                {
                    frmThongBaoTC thongBao = new frmThongBaoTC("Xóa tài khoản thành công");
                    thongBao.ShowDialog();
                }
                else
                {
                    frmThongBaoTC thongBao = new frmThongBaoTC("Account deleted successfully");
                    thongBao.ShowDialog();
                }
                frmDangNhap dangNhap = new frmDangNhap();
                dangNhap.Show();
                FORM.form.Hide();
            }

        }

        private void btnCloseDelete_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlDelete);
            txtDelete.Text = "";
            btnXoaTaiKhoan.Enabled = false;
        }

        private void txtDelete_TextChanged(object sender, EventArgs e)
        {
            if (txtDelete.Text != lblUsername.Text)
            {
                btnXoaTaiKhoan.Enabled = false;
            }
            else
            {
                btnXoaTaiKhoan.Enabled = true;
            }
        }
        //Dang xuat
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.DaDangNhap = false;
            Properties.Settings.Default.Save();
            Properties.Settings.Default.UserID = 0;
            Properties.Settings.Default.Save();
            if (currentLanguage == "vi-VN")
            {
                frmThongBaoTC thongBaoDXTC = new frmThongBaoTC("Đăng xuất thành công");
                thongBaoDXTC.ShowDialog();
            }
            else
            {
                frmThongBaoTC thongBaoDXTC = new frmThongBaoTC("Logged out successfully");
                thongBaoDXTC.ShowDialog();
            }

            frmDangNhap dangNhap = new frmDangNhap();
            dangNhap.Show();
            FORM.form.Hide();
        }

        private void frmAccountInfo_Paint(object sender, PaintEventArgs e)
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
