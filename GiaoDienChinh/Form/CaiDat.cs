using MimeKit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Smtp;

namespace GiaoDienChinh
{
    public partial class frmCaiDat : Form
    {
        public frmCaiDat()
        {
            InitializeComponent();
            DoiMau();
        }
        private void DoiMau()
        {
            pnlGiaoDien.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlGiaoDien.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlGiaoDien.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlGiaoDien.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            pnlChucNang.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlChucNang.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlChucNang.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlChucNang.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            pnlGioiThieu.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlGioiThieu.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlGioiThieu.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlGioiThieu.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
            pnlPhanHoi.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            pnlPhanHoi.FillColor4 = ColorTranslator.FromHtml("#0A1A3a");
            pnlPhanHoi.FillColor = ColorTranslator.FromHtml("#0F4C75");
            pnlPhanHoi.FillColor2 = ColorTranslator.FromHtml("#0F4C75");
        }
        private void btnThoat_Click(object sender, EventArgs e)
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


        
        private void LoadNgonNgu()
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (string.IsNullOrEmpty(currentLanguage))
            {
                currentLanguage = "vi-VN";
            }
            if (currentLanguage == "vi-VN")
            {
                cbxNgonNgu.SelectedIndex = 0;
            }
            else
            {
                cbxNgonNgu.SelectedIndex = 1;
            }
            if (currentLanguage == "vi-VN")
            {
                lblTieuDe.Text = "Cài Đặt";
                lblTangToc.Text = "Tăng tốc độ phát âm";
                lblChonNgonNgu.Text = "Chọn ngôn ngữ hiển thị";
                lblDark.Text = "Chế độ tối";
                lblLSTT.Text = "Thêm từ vào lịch sử";
                lblTYT.Text = "Thêm từ yêu thích";
                btnGioiThieu.Text = "Giới thiệu từ điển";
                btnPhanHoi.Text = "Gửi phản hồi";
            }
            else
            {
                lblTieuDe.Text = "Setting";
                lblTangToc.Text = "Increase the speed of pronunciation";
                lblChonNgonNgu.Text = "Language";
                lblDark.Text = "Dark mode";
                lblLSTT.Text = "Add to history";
                lblTYT.Text = "Add to favorites";
                btnGioiThieu.Text = "About the dictionary";
                btnPhanHoi.Text = "Send feedback";
            }
        }
        private void LoadToggle()
        {
            toggleToi.Checked = Properties.Settings.Default.DarkMode;
            toggleTangToc.Checked = Properties.Settings.Default.FastPlaybackMode;
            toggleLSTT.Checked = Properties.Settings.Default.History;
            toggleTYT.Checked = Properties.Settings.Default.Favorite;
        }

        private void frmCaiDat_Load(object sender, EventArgs e)
        {
            LoadToggle();
            LoadNgonNgu();
        }


        private void toggleTangToc_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.FastPlaybackMode = toggleTangToc.Checked;
            Properties.Settings.Default.Save();
        }

        private void cbxNgonNgu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxNgonNgu.SelectedItem == "Tiếng Việt")
            {
                Properties.Settings.Default.CurrentLanguage = "vi-VN";
            }
            else
            {
                Properties.Settings.Default.CurrentLanguage = "en-US";
            }
            Properties.Settings.Default.Save();
            LoadNgonNgu();
        }

        private void toggleToi_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DarkMode = toggleToi.Checked;
            Properties.Settings.Default.Save();
            this.Invalidate();
        }

        private void frmCaiDat_Paint(object sender, PaintEventArgs e)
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

        private void toggleLSTT_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.History = toggleLSTT.Checked;
            Properties.Settings.Default.Save();
        }

        private void toggleTYT_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Favorite = toggleTYT.Checked;
            Properties.Settings.Default.Save();
        }

        private void btnGioiThieu_Click(object sender, EventArgs e)
        {
            pnlFormCon.Controls.Clear();
            frmGioiThieu lstt = new frmGioiThieu();
            lstt.TopLevel = false;
            pnlFormCon.Controls.Add(lstt);
            lstt.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private void btnThoat_MouseEnter(object sender, EventArgs e)
        {
            btnThoat.FillColor = ColorTranslator.FromHtml("#C62828");
            btnThoat.Image = Properties.Resources.left__2_;

        }



        private void btnThoat_MouseLeave(object sender, EventArgs e)
        {
            btnThoat.FillColor = Color.Transparent;
        }

        private void btnPhanHoi_Click(object sender, EventArgs e)
        {
            animation.Show(pnlPhanHoi);
            this.AcceptButton = btnPhanHoi;
        }

        private void btnCLosePhanHoi_Click(object sender, EventArgs e)
        {
            animation.Hide(pnlPhanHoi);
        }
        private void btnClosePhanHoi_MouseEnter(object sender, EventArgs e)
        {
            btnCLosePhanHoi.FillColor = ColorTranslator.FromHtml("#C62828");

        }



        private void btnClosePhanHoi_MouseLeave(object sender, EventArgs e)
        {
            btnCLosePhanHoi.FillColor = Color.Transparent;
        }
        
        private void SendPhanHoi(string phanhoi)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Từ điển Anh-Việt", "baoluongxuan@gmail.com"));
            message.To.Add(new MailboxAddress("", "baoluongxuan@gmail.com"));
            message.Subject = "Phản hồi từ người dùng";

            message.Body = new TextPart("plain")
            {
                Text =
                $"Nội dung phản hồi:\n{phanhoi}\n\n" +
                $"Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}"
            };

            using (var client = new SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                client.Authenticate("baoluongxuan@gmail.com", "imjbmuiokoauonpp");
                client.Send(message);
                client.Disconnect(true);
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if(rtbPhanHoi.Text == "")
            {
                return;
            }
            SendPhanHoi(rtbPhanHoi.Text);


            if(Properties.Settings.Default.CurrentLanguage == "vi-VN")
            {
                frmThongBaoTC f = new frmThongBaoTC("Gửi phản hồi thành công");
                f.ShowDialog();
            }
            else
            {
                frmThongBaoTC f = new frmThongBaoTC("Feedback sent successfully");
                f.ShowDialog();
            }
            animation.Hide(pnlPhanHoi);
            rtbPhanHoi.Text = "";

        }
    }
}
