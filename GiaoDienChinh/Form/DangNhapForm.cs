using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text;
using MimeKit;
using MailKit.Net.Smtp;
using System.Text.RegularExpressions;
using System.Drawing.Drawing2D;
namespace GiaoDienChinh
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
            txtSo1.MaxLength = 1;
            txtSo2.MaxLength = 1;
            txtSo3.MaxLength = 1;
            txtSo4.MaxLength = 1;
            DoiMau();
            this.AcceptButton = null;
            HuyFocus();


        }
        private void DoiMau()
        {
            btnDangNhapXanh.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnTaoTaiKhoan.FillColor = ColorTranslator.FromHtml("#2E7D32");
            btnOk.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnDangKiXanh.FillColor = ColorTranslator.FromHtml("#2E7D32");
            btnNext.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnTiepTheo.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            lnkCoTaiKhoan.LinkColor = ColorTranslator.FromHtml("#0A1A3A");
            lnkQuenMatKhau.LinkColor = ColorTranslator.FromHtml("#0A1A3A");

        }

        private void HuyFocus()
        {
            btnDangNhap.TabStop = false;
            btnDangKi.TabStop = false;
            btnSkip.TabStop = false;
        }
        private void frmDangNhap_Paint(object sender, PaintEventArgs e)
        {
            int w = this.Width;
            int h = this.Height;

            Rectangle rect = new Rectangle(0, 0, w, h);
            LinearGradientBrush brush = new LinearGradientBrush
            (
                rect,
                ColorTranslator.FromHtml("#0A1A3A"),
                ColorTranslator.FromHtml("#0F4C75"),
                LinearGradientMode.Vertical
            );

            e.Graphics.FillRectangle(brush, rect);
        }









        //DangNhap
        private void btnDangNhap_Click(object sender, EventArgs e)
        {

            pnlDangNhap.Visible = true;
            pnlBaNut.Visible = false;
            this.AcceptButton = btnDangNhapXanh;
            HuyFocus();
        }
        private void btnClosePanelDangNhap_MouseEnter(object sender, EventArgs e)
        {
            btnClosePanelDangNhap.ForeColor = Color.White;
            btnClosePanelDangNhap.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnClosePanelDangNhap_MouseLeave(object sender, EventArgs e)
        {
            btnClosePanelDangNhap.ForeColor = Color.Black;
            btnClosePanelDangNhap.FillColor = Color.Transparent;
        }
        private void txtTenNguoiDung_Enter(object sender, EventArgs e)
        {
            if (txtTenNguoiDung.Text == "Tên người dùng")
            {
                txtTenNguoiDung.Text = "";
                txtTenNguoiDung.ForeColor = Color.Black;
            }
        }
        private void txtTenNguoiDung_Leave(object sender, EventArgs e)
        {
            if (txtTenNguoiDung.Text == "")
            {
                txtTenNguoiDung.Text = "Tên người dùng";
                txtTenNguoiDung.ForeColor = Color.Gray;
            }
        }
        private void txtTenNguoiDung_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
            if (!char.IsDigit(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != '_' && e.KeyChar != '.' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }
        private void btnClosePanelDangNhap_Click(object sender, EventArgs e)
        {
            pnlDangNhap.Visible = false;
            pnlBaNut.Visible = true;
            txtTenNguoiDung.Text = "";
            txtMatKhau.getText = "";
            lblBaoLoiDangNhap.Text = "";
            this.AcceptButton = null;
        }
        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            pnlDangNhap.Visible = false;
            pnlDangKi.Visible = true;
            txtTenNguoiDung.Text = "";
            txtMatKhau.getText = "";
            lblBaoLoiDangNhap.Text = "";
            this.AcceptButton = btnDangKiXanh;
        }
        private async void btnDangNhapXanh_Click(object sender, EventArgs e)
        {
            if (txtTenNguoiDung.Text == "" || txtTenNguoiDung.Text == "Tên người dùng")
            {
                lblBaoLoiDangNhap.Text = "Chưa nhập tên người dùng!";
            }
            else if (txtMatKhau.getText == "" || txtMatKhau.getText == "Mật khẩu")
            {
                lblBaoLoiDangNhap.Text = "Chưa nhập mật khẩu!";
            }
            else
            {
                string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
                string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    //xac thuc
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    string url = $"rest/v1/taikhoan?username=eq.{txtTenNguoiDung.Text}&password=eq.{txtMatKhau.getText}";
                    //gui request
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JArray data = JArray.Parse(json);
                        //{ "id": 1, "username": "bao", "password": "123" }
                        if (data.Count > 0)
                        {
                            ID.id = (long)data[0]["id"];
                            txtTenNguoiDung.Text = "";
                            txtMatKhau.getText = "";
                            lblBaoLoiDangNhap.Text = "";
                            frmThongBaoTC thongBao = new frmThongBaoTC("Đăng nhập thành công");
                            thongBao.ShowDialog();
                            pnlDangNhap.Visible = false;
                            pnlBaNut.Visible = true;
                            Properties.Settings.Default.DaDangNhap = true;
                            Properties.Settings.Default.Save();
                            Properties.Settings.Default.UserID = ID.id;
                            Properties.Settings.Default.Save();
                            if (FORM.form != null)
                            {
                                FORM.form.Show();
                            }
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            lblBaoLoiDangNhap.Text = "Sai tên người dùng hoặc mật khẩu!";
                        }
                    }
                }
            }
        }








        //DangKi
        private void btnDangKi_Click(object sender, EventArgs e)
        {

            pnlDangKi.Visible = true;
            pnlBaNut.Visible = false;
            this.AcceptButton = btnDangKiXanh;
            HuyFocus();
        }
        private void txtTenDangKi_Enter(object sender, EventArgs e)
        {
            if (txtTenDangKi.Text == "Tên người dùng")
            {
                txtTenDangKi.Text = "";
                txtTenDangKi.ForeColor = Color.Black;
            }
        }
        private void txtTenDangKi_Leave(object sender, EventArgs e)
        {
            if (txtTenDangKi.Text == "")
            {
                txtTenDangKi.Text = "Tên người dùng";
                txtTenDangKi.ForeColor = Color.Gray;
            }
        }
        private void txtTenDangKi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
            if (!char.IsDigit(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != '_' && e.KeyChar != '.' && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }
        private async void btnDangKiXanh_Click(object sender, EventArgs e)
        {
            if (txtTenDangKi.Text == "Tên người dùng" || txtTenDangKi.Text == "")
            {
                lblBaoLoiDangKi.Text = "Chưa nhập tên người dùng!";
            }
            else if (txtTenDangKi.Text.Length < 3 || txtTenDangKi.Text.Length > 20)
            {
                lblBaoLoiDangKi.Text = "Tên người dùng phải từ 3 - 20 ký tự!";
            }
            else if (txtMatKhauDangKi.getText == "Mật khẩu" || txtMatKhauDangKi.getText == "")
            {
                lblBaoLoiDangKi.Text = "Chưa nhập mật khẩu!";
            }
            else if (txtMatKhauDangKi.getLength < 8 || txtMatKhauDangKi.getLength > 20)
            {
                lblBaoLoiDangKi.Text = "Mật khẩu phải từ 8 - 20 ký tự!";
            }
            else if (txtXacNhanMatKhau.getText == "Nhập lại mật khẩu" || txtXacNhanMatKhau.getText == "")
            {
                lblBaoLoiDangKi.Text = "Chưa xác nhận mật khẩu!";
            }
            else if (txtXacNhanMatKhau.getText != txtMatKhauDangKi.getText)
            {
                lblBaoLoiDangKi.Text = "Mật khẩu không trùng khớp!";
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
                    string url = $"rest/v1/taikhoan?username=eq.{txtTenDangKi.Text}";
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JArray data = JArray.Parse(json);
                        if (data.Count > 0)
                        {
                            lblBaoLoiDangKi.Text = "Tên người dùng đã tồn tại";
                        }
                        else
                        {

                            var newUser = new
                            {
                                username = txtTenDangKi.Text,
                                password = txtMatKhauDangKi.getText,
                            };
                            string newUserJson = JsonConvert.SerializeObject(newUser);
                            StringContent content = new StringContent(newUserJson, Encoding.UTF8, "application/json");
                            client.DefaultRequestHeaders.Add("Prefer", "return=representation");
                            HttpResponseMessage insertResponse = await client.PostAsync("rest/v1/taikhoan", content);

                            if (insertResponse.IsSuccessStatusCode)
                            {
                                string insertJson = await insertResponse.Content.ReadAsStringAsync();
                                JArray insertedData = JArray.Parse(insertJson);
                                if (insertedData.Count > 0)
                                {
                                    ID.id = (long)insertedData[0]["id"];
                                }

                                txtTenDangKi.Text = "";
                                txtMatKhauDangKi.getText = "";
                                txtXacNhanMatKhau.getText = "";
                                lblBaoLoiDangKi.Text = "";
                                frmThongBaoTC thongBao = new frmThongBaoTC("Đăng kí thành công");
                                thongBao.ShowDialog();
                                pnlDangKi.Visible = false;
                                pnlBaNut.Visible = true;
                                Properties.Settings.Default.DaDangNhap = true;
                                Properties.Settings.Default.Save();
                                Properties.Settings.Default.UserID = ID.id;
                                Properties.Settings.Default.Save();
                                if (FORM.form != null)
                                {
                                    FORM.form.Show();
                                }
                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                        }
                    }
                }
            }
        }

        private void lnkCoTaiKhoan_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlDangKi.Visible = false;
            pnlDangNhap.Visible = true;
            txtTenDangKi.Text = "";
            txtMatKhauDangKi.getText = "";
            txtXacNhanMatKhau.getText = "";
            lblBaoLoiDangKi.Text = "";
            this.AcceptButton = btnDangNhapXanh;
        }
        private void btnClosePanelDangKi_MouseEnter(object sender, EventArgs e)
        {
            btnClosePanelDangKi.ForeColor = Color.White;
            btnClosePanelDangKi.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnClosePanelDangKi_MouseLeave(object sender, EventArgs e)
        {
            btnClosePanelDangKi.ForeColor = Color.Black;
            btnClosePanelDangKi.FillColor = Color.Transparent;
        }
        private void btnClosePanelDangKi_Click(object sender, EventArgs e)
        {
            pnlDangKi.Visible = false;
            pnlBaNut.Visible = true;
            txtTenDangKi.Text = "";
            txtMatKhauDangKi.getText = "";
            txtXacNhanMatKhau.getText = "";
            lblBaoLoiDangKi.Text = "";
            this.AcceptButton = null;
        }









        //Skip

        private void btnSkip_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.DaDangNhap = true;
            Properties.Settings.Default.Save();
            Properties.Settings.Default.UserID = 0;
            Properties.Settings.Default.Save();
            frmThongBaoTC thongBao = new frmThongBaoTC("Welcome to Dictionary");
            thongBao.ShowDialog();
            if (FORM.form != null)
            {
                FORM.form.Show();
            }
            this.DialogResult = DialogResult.OK;
            this.Close();

        }















        //Quen mat khau, doi mat khau
        private void lnkQuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnlEmail.Visible = true;
            pnlDangNhap.Visible = false;
            txtEmail.Text = "Địa chỉ Email";
            txtEmail.ForeColor = Color.Gray;
            txtTenNguoiDung.Text = "";
            txtMatKhau.getText = "";
            lblBaoLoiEmail.Text = "";
            this.ActiveControl = null;
            this.AcceptButton = btnNext;
        }
        private void btnCloseEmail_MouseEnter(object sender, EventArgs e)
        {
            btnCloseEmail.ForeColor = Color.White;
            btnCloseEmail.FillColor = ColorTranslator.FromHtml("#C62828");
        }
        private void btnCloseEmail_MouseLeave(object sender, EventArgs e)
        {
            btnCloseEmail.ForeColor = Color.Black;
            btnCloseEmail.FillColor = Color.Transparent;
        }
        private void btnCloseEmail_Click(object sender, EventArgs e)
        {
            pnlEmail.Visible = false;
            pnlBaNut.Visible = true;
            txtEmail.Text = "";
            lblBaoLoiEmail.Text = "";
            this.AcceptButton = null;
        }
        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (txtEmail.Text == "Địa chỉ Email")
            {
                txtEmail.Text = "";
                txtEmail.ForeColor = Color.Black;
            }
        }
        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (txtEmail.Text == "")
            {
                txtEmail.Text = "Địa chỉ Email";
                txtEmail.ForeColor = Color.Gray;
            }
        }
        private string code;
        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "" || txtEmail.Text == "Địa chỉ Email")
            {
                lblBaoLoiEmail.Text = "Chưa nhập Email!";
            }
            else if (!IsValidEmail(txtEmail.Text))
            {
                lblBaoLoiEmail.Text = "Email không hợp lệ!";
            }
            else
            {
                string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
                string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(baseUrl);
                    //xac thuc
                    client.DefaultRequestHeaders.Add("apikey", apiKey);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                    string url = $"rest/v1/taikhoan?email=eq.{txtEmail.Text}";
                    //gui request
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        JArray data = JArray.Parse(json);
                        //{ "id": 1, "username": "bao", "password": "123" }
                        if (data.Count > 0)
                        {
                            Random rand = new Random();
                            code = rand.Next(1000, 9999).ToString();
                            SendCode(txtEmail.Text, code);
                            pnlMa.Visible = true;
                            pnlEmail.Visible = false;
                            this.AcceptButton = btnTiepTheo;
                        }
                        else
                        {
                            lblBaoLoiEmail.Text = "Email không tồn tại!";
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
            pnlMa.Visible = false;
            pnlBaNut.Visible = true;
            txtSo1.Text = "";
            txtSo2.Text = "";
            txtSo3.Text = "";
            txtSo4.Text = "";
        }
        private void btnCloseMa_MouseEnter(Object sender, EventArgs e)
        {
            btnCloseMa.FillColor = ColorTranslator.FromHtml("#C62828");
            btnCloseMa.ForeColor = Color.White;
        }
        private void btnCloseMa_MouseLeave(Object sender, EventArgs e)
        {
            btnCloseMa.ForeColor = Color.Black;
            btnCloseMa.FillColor = Color.Transparent;
        }
        private void txtSo1_TextChanged(object sender, EventArgs e)
        {
            if (txtSo1.Text != "" && txtSo2.Text != "" && txtSo3.Text != "" && txtSo4.Text != "")
            {
                btnTiepTheo.Enabled = true;
            }
            else
            {
                btnTiepTheo.Enabled = false;
            }
        }
        private void txtSo1_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private async void btnTiepTheo_Click(object sender, EventArgs e)
        {
            string tmp = txtSo1.Text + txtSo2.Text + txtSo3.Text + txtSo4.Text;
            if (tmp == code)
            {
                pnlPassword.Visible = true;
                pnlMa.Visible = false;
                txtMatKhauMoi.getText = "";
                txtXacNhanMatKhauMoi.getText = "";
                this.AcceptButton = btnOk;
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
        private void btnClosePassword_Click(object sender, EventArgs e)
        {
            pnlPassword.Visible = false;
            pnlBaNut.Visible = true;
        }
        private void btnClosePassword_MouseEnter(Object sender, EventArgs e)
        {
            btnClosePassword.FillColor = Color.Red;
            btnClosePassword.ForeColor = Color.White;
        }
        private void btnClosePassword_MouseLeave(Object sender, EventArgs e)
        {
            btnClosePassword.ForeColor = Color.Black;
            btnClosePassword.FillColor = Color.Transparent;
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


        private async void btnOk_Click(object sender, EventArgs e)
        {
            if (txtMatKhauMoi.getText == "Mật khẩu" || txtMatKhauMoi.getText == "")
            {
                lblLoiPassword.Text = "Chưa nhập mật khẩu!";
            }
            else if (txtMatKhauMoi.getLength < 8 || txtMatKhauMoi.getLength > 20)
            {
                lblLoiPassword.Text = "Mật khẩu phải từ 8 - 20 ký tự!";
            }
            else if (txtXacNhanMatKhauMoi.getText == "Nhập lại mật khẩu" || txtXacNhanMatKhauMoi.getText == "")
            {
                lblLoiPassword.Text = "Chưa xác nhận mật khẩu!";
            }
            else if (txtXacNhanMatKhauMoi.getText != txtMatKhauMoi.getText)
            {
                lblLoiPassword.Text = "Mật khẩu không trùng khớp!";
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
                        password = txtMatKhauMoi.getText,
                    };
                    string jsonBody = JsonConvert.SerializeObject(updatePassword);
                    StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // Gọi PATCH để cập nhật password cho user có email
                    string url = $"rest/v1/taikhoan?email=eq.{txtEmail.Text}";
                    HttpResponseMessage response = await client.PatchAsync(url, content);
                }
                pnlPassword.Visible = false;
                pnlBaNut.Visible = true;
            }
        }

        private void frmDangNhap_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(this.DialogResult != DialogResult.OK)
            {
                Application.Exit();
            }
            
        }
    }
}
