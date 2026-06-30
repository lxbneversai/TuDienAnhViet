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

namespace GiaoDienChinh
{
    public partial class frmTrungGianOnTapVaFlashcard : Form
    {
        public frmTrungGianOnTapVaFlashcard()
        {
            InitializeComponent();
            LoadNgonNgu();
        }
        private void LoadNgonNgu()
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "en-US")
            {
                lblTieuDe.Text = "Review";
            }
        }
        private List<SearchHistoryModel> historyData = new List<SearchHistoryModel>();
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;
        }
        private void btnOnTap_Click(object sender, EventArgs e)
        {
            if (historyData.Count < 4)
            {
                MessageBox.Show("Không có đủ 4 từ để ôn tập!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            pnlFormCon.Controls.Clear();
            frmMoOnTap f = new frmMoOnTap();
            f.TopLevel = false;
            pnlFormCon.Controls.Add(f);
            f.Dock = DockStyle.Fill;
            f.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }
        public void SetHistoryData(List<SearchHistoryModel> history)
        {
            historyData = history;
        }

        private void btnFlashCard_Click(object sender, EventArgs e)
        {
            if (historyData.Count == 0)
            {
                MessageBox.Show("Không có từ nào để tạo Flashcard!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            pnlFormCon.Controls.Clear();
            frmFlashCard flashCardForm = new frmFlashCard(historyData); // Truyền dữ liệu lịch sử
            flashCardForm.TopLevel = false;
            flashCardForm.FormBorderStyle = FormBorderStyle.None;
            flashCardForm.Dock = DockStyle.Fill;
            pnlFormCon.Controls.Add(flashCardForm);
            flashCardForm.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frmTrungGianOnTapVaFlashcard_Paint(object sender, PaintEventArgs e)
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

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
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
    }
}
