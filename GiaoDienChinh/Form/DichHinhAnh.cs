using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace GiaoDienChinh
{
    public partial class DichHinhAnh : Form
    {
        private string imagePath = "";
        private static TesseractEngine ocrEngine;
        public DichHinhAnh()
        {
            InitializeComponent();
            DoiMau();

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
            btnChoose.FillColor = ColorTranslator.FromHtml("#0A1A3A");
        }
        private string currentLanguage = Properties.Settings.Default.CurrentLanguage;
        private void DichHinhAnh_Load(object sender, EventArgs e)
        {
            if (currentLanguage == "vi-VN")
            {
                lblTieuDe.Text = "Dịch Hình Ảnh";
                labelAnh.Text = "Anh";
                labelViet.Text = "Việt";
                btnChoose.Text = "Chọn hình";
                btnTranslate.Text = "Dịch";
            }
            else
            {
                lblTieuDe.Text = "Translate Image";
                labelAnh.Text = "English";
                labelViet.Text = "Vietnamese";
                btnChoose.Text = "Choose image";
                btnTranslate.Text = "Translate";
            }
            try
            {
                string tessDataPath = Path.Combine(Application.StartupPath, "tessdata");

                if (!Directory.Exists(tessDataPath))
                {
                    MessageBox.Show("Không tìm thấy thư mục tessdata.\n" + tessDataPath,
                        "Thiếu dữ liệu OCR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (ocrEngine == null)
                {
                    ocrEngine = new TesseractEngine(tessDataPath, "eng", EngineMode.Default);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo Tesseract Engine:\n" + ex.ToString(),
                    "Lỗi OCR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void PicImage_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void PicImage_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length == 0) return;

                string dropped = files[0];
                string ext = Path.GetExtension(dropped).ToLower();

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                {
                    LoadImageToPictureBox(dropped);
                    MessageBox.Show("Ảnh đã được tải lên!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Chỉ chấp nhận ảnh: .jpg .jpeg .png .bmp",
                        "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thả ảnh:\n" + ex.ToString());
            }
        }
        private void btnChoose_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                dlg.Title = "Chọn ảnh";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    LoadImageToPictureBox(dlg.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn ảnh:\n" + ex.ToString());
            }
        }
        private void LoadImageToPictureBox(string path)
        {
            imagePath = path;

            if (picImage.Image != null)
            {
                var old = picImage.Image;
                picImage.Image = null;
                old.Dispose();
            }

            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var img = Image.FromStream(fs))
            {
                picImage.Image = new Bitmap(img);
            }
        }
        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            if (picImage.Image == null)
            {
                MessageBox.Show("Hãy chọn hoặc kéo thả ảnh!", "Thông báo");
                return;
            }

            btnTranslate.Enabled = false;
            txtResult.Text = "Đang xử lý OCR...";

            try
            {
                if (ocrEngine == null)
                {
                    MessageBox.Show("OCR Engine chưa khởi tạo!", "Lỗi");
                    return;
                }
                string tempPath = imagePath;
                if (string.IsNullOrEmpty(tempPath))
                {
                    tempPath = Path.Combine(Path.GetTempPath(), "ocr_temp.png");
                    picImage.Image.Save(tempPath);
                }
                string extracted = "";
                using (var pix = Pix.LoadFromFile(tempPath))
                using (var page = ocrEngine.Process(pix))
                    extracted = page.GetText();

                if (string.IsNullOrWhiteSpace(extracted))
                {
                    txtResult.Text = "Không nhận được chữ trong ảnh.";
                    return;
                }

                if (extracted.Length > 450)
                    extracted = extracted.Substring(0, 450);

                if (currentLanguage == "vi-VN")
                {
                    txtResult.Text = "Đang dịch...";
                }
                else
                {
                    txtResult.Text = "Translating...";
                }
                string translated = await TranslateWithMyMemoryAsync(extracted, "en", "vi");
                translated = NormalizeVietnameseText(translated);

                txtResult.Text = translated == "" ? "(Không dịch được)" : translated;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi OCR hoặc dịch:\n" + ex.ToString());
            }
            finally
            {
                btnTranslate.Enabled = true;
            }
        }
        private async Task<string> TranslateWithMyMemoryAsync(string text, string from, string to)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url =
                        $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={from}|{to}";

                    var json = await client.GetStringAsync(url);

                    using (JsonDocument doc = JsonDocument.Parse(json))
                    {
                        var root = doc.RootElement;

                        if (root.TryGetProperty("responseData", out var rd))
                            if (rd.TryGetProperty("translatedText", out var tt))
                                return tt.GetString() ?? "";
                    }
                }
            }
            catch { }

            return "";
        }
        private string NormalizeVietnameseText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            text = text.Trim();
            text = Regex.Replace(text, @"\s{2,}", " ");
            text = Regex.Replace(text, @"\s*([.,:;!?])\s*", "$1 ");

            return text;
        }
        private void btnThoatDHA_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void DichHinhAnh_Paint(object sender, PaintEventArgs e)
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
