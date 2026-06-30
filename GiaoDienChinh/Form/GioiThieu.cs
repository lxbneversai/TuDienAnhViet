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
    public partial class frmGioiThieu : Form
    {
        public frmGioiThieu()
        {
            InitializeComponent();
            LoadNgonNgu();
        }
        private void LoadNgonNgu()
        {
            string currentLanguage = Properties.Settings.Default.CurrentLanguage;
            if (currentLanguage == "en-US")
            {
                lblTieuDe.Text = "About the dictionary";
                label1.Text = "Our English–Vietnamese Dictionary is a modern vocabulary learning application designed to help users look up and memorize English words in a visual, effective, and convenient way.\r\n\r\nThe application provides comprehensive information for each word, including phonetic transcription, pronunciation audio, illustrative images, parts of speech, and clear example sentences, helping learners understand meanings and usage in real contexts.\r\n\r\nIn addition to basic word lookup, the dictionary integrates text translation and image translation, enabling users to quickly comprehend content in just a few steps. The user account system allows storage of search history, favorite words, and tracking of personal learning progress.\r\n\r\nThe review section is diversely designed with flashcards and quizzes, supporting users in reinforcing knowledge, retaining vocabulary long-term, and actively assessing their understanding.\r\n\r\nFurthermore, the settings section allows flexible customization of the learning experience, such as dark mode, application language selection, adjustable pronunciation speed, as well as enabling or disabling search history and favorite word lists.\r\n\r\nWith a user-friendly interface and a wide range of smart features, this English–Vietnamese Dictionary is a useful tool for students and anyone learning English.";
                label1.Font = new Font(label1.Font.FontFamily, 14);
            }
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

        private void frmGioiThieu_Paint(object sender, PaintEventArgs e)
        {
            if (Properties.Settings.Default.DarkMode)
            {
                label1.ForeColor = Color.White;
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

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;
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
    }

}
