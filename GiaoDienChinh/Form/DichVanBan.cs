using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Asn1;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Http;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    public partial class DichVanBan : Form
    {
        public DichVanBan()
        {
            InitializeComponent();
            DoiMau();
            this.AcceptButton = btnTranslate;

        }
        private void DoiMau()
        {
            plAnh.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            plAnh.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            plAnh.FillColor = ColorTranslator.FromHtml("#0F4C75");
            plAnh.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            plViet.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            plViet.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            plViet.FillColor = ColorTranslator.FromHtml("#0F4C75");
            plViet.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            btnTranslate.FillColor = ColorTranslator.FromHtml("#0A1A3A");
        }

        private void DichVanBan_Load(object sender, EventArgs e)
        {
            txtInput.MaxLength = 500;
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "vi-VN")
            {
                lblTieuDe.Text = "Dịch Văn Bản";
                labelAnh.Text = "Anh";
                labelViet.Text = "Việt";
                btnTranslate.Text = "Dịch";
                lblCount.Text = "Số ký tự: 0/500";
            }
            else
            {
                lblTieuDe.Text = "Translate Text";
                labelAnh.Text = "English";
                labelViet.Text = "Vietnamese";
                btnTranslate.Text = "Translate";
                lblCount.Text = "Characters: 0/500";
            }
            // Bo góc lần đầu khi load form và panel
        }

        // Hàm bo góc cho Form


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

        private void plAnh_Paint(object sender, PaintEventArgs e)
        {
            int w = plAnh.Width;
            int h = plAnh.Height;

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

        private void plViet_Paint(object sender, PaintEventArgs e)
        {
            int w = plViet.Width;
            int h = plViet.Height;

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

        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "vi-VN")
            {
                txtResult.Text = "Đang dịch...";
            }
            else
            {
                txtResult.Text = "Translating...";
            }

            string word = txtInput.Text.Trim();
            string transUrl = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(word)}&langpair=en|vi";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string response = await client.GetStringAsync(transUrl);
                    JObject json = JObject.Parse(response);
                    string translatedText = json["responseData"]["translatedText"].ToString();
                    txtResult.Text = translatedText;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi dịch: " + ex.Message);
                }
            }
        }

        private void txtInput_TextChanged_1(object sender, EventArgs e)
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "vi-VN")
            {
                int count = txtInput.Text.Length;
                lblCount.Text = $"Số ký tự: {count}/500";
                lblCount.ForeColor = count == 500 ? Color.Red : Color.Black;
            }
            else
            {
                int count = txtInput.Text.Length;
                lblCount.Text = $"Number of characters: {count}/500";
                lblCount.ForeColor = count == 500 ? Color.Red : Color.Black;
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

        private void DichVanBan_Paint(object sender, PaintEventArgs e)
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
