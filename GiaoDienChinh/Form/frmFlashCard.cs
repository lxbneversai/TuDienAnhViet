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
    public partial class frmFlashCard : Form
    {
        int slideStartX;
        int slideTargetX;
        float slideProgress = 0f;
        public frmFlashCard() : this(new List<SearchHistoryModel>()) { }
        float anim = 0f;
        bool isFlipping = false;
        bool hasFlipped = false;

        int originalWidth;
        int originalLeft;
        bool isSliding = false;
        List<Flashcard> cards = new List<Flashcard>();
        int currentIndex = 0;
        bool isFront = true;
        public frmFlashCard(List<SearchHistoryModel> history)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            panelCard.DoubleBuffered(true);
            foreach (var item in history)
            {
                cards.Add(new Flashcard(item.Word, item.BriefDefinition));
            }
        }

        private void btnTroLai_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;

        }
        private void CenterPanelCard()
        {
            Control parent = panelCard.Parent;
            panelCard.Left = (parent.ClientSize.Width - panelCard.Width) / 2;
            panelCard.Top = (parent.ClientSize.Height - panelCard.Height) / 2;
        }

        private void frmFlashCard_Load(object sender, EventArgs e)
        {
            btnNext.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            btnPrev.FillColor = ColorTranslator.FromHtml("#0A1A3A");

            panelCard.FillColor3 = ColorTranslator.FromHtml("#0A1A3A");
            panelCard.FillColor4 = ColorTranslator.FromHtml("#0A1A3A");
            panelCard.FillColor = ColorTranslator.FromHtml("#0F4C75");
            panelCard.FillColor2 = ColorTranslator.FromHtml("#0F4C75");

            slideTimer.Tick += slideTimer_Tick;
            panelCard.Anchor = AnchorStyles.None;
            panelCard.Dock = DockStyle.None;
            CenterPanelCard();
            ShowCard();

            panelCard.Click += panelCard_Click;
            lblCard.Click += panelCard_Click;

            lblCard.AutoSize = false;
            lblCard.TextAlign = ContentAlignment.MiddleCenter;
            lblCard.Anchor = AnchorStyles.None;
            CenterLabel();


        }
        void ShowCard()
        {
            if (cards == null || cards.Count == 0)
            {
                lblCard.Text = "Không có từ flash card nào hết";
                lblCardIndex.Text = "0/0";
                btnNext.Enabled = false;
                btnPrev.Enabled = false;
                return;
            }

            lblCard.Text = isFront ? cards[currentIndex].Question : cards[currentIndex].Answer;
            lblCardIndex.Text = $"{currentIndex + 1}/{cards.Count}";

            btnNext.Enabled = currentIndex < cards.Count - 1;
            btnPrev.Enabled = currentIndex > 0;

            CenterLabel();
        }
        private void CenterLabel()
        {
            lblCard.Width = panelCard.Width;
            lblCard.Height = panelCard.Height;
            lblCard.Left = 0;
            lblCard.Top = 0;
        }
        private void panelCard_Click(object sender, EventArgs e)
        {
            if (isFlipping || isSliding) return;

            isFlipping = true;
            anim = 0f;
            hasFlipped = false;

            originalWidth = panelCard.Width;
            flipTimer.Start();
        }

        private void slideTimer_Tick(object sender, EventArgs e)
        {
            slideProgress += 0.06f;
            if (slideProgress >= 1f)
            {
                panelCard.Left = slideTargetX;
                slideTimer.Stop();
                isSliding = false;
                return;
            }
            float t = 1 - (float)Math.Pow(1 - slideProgress, 3);

            panelCard.Left = (int)(slideStartX + (slideTargetX - slideStartX) * t);
            CenterLabel();
        }
        private void flipTimer_Tick(object sender, EventArgs e)
        {
            if (isSliding) return;
            anim += 0.1f;
            flipTimer.Interval = 16;
            if (anim >= 1f)
            {
                panelCard.Width = originalWidth;
                CenterPanelCard();
                lblCard.Visible = true;

                flipTimer.Stop();
                isFlipping = false;
                return;
            }
            float t = anim < 0.5f ? 2 * anim * anim : 1 - (float)Math.Pow(-2 * anim + 2, 2) / 2;
            float scaleX = anim < 0.5f ? 1 - t * 2 : (t - 0.5f) * 2;
            scaleX = Math.Max(scaleX, 0.05f);
            int newWidth = (int)(originalWidth * scaleX);
            panelCard.Width = newWidth;
            int centerX = (panelCard.Parent.ClientSize.Width - originalWidth) / 2;
            panelCard.Left = centerX + (originalWidth - newWidth) / 2;
            CenterLabel();

            if (!hasFlipped && anim > 0.48f)
            {
                isFront = !isFront;
                ShowCard();
                lblCard.Visible = false;
                hasFlipped = true;
            }

            if (anim > 0.7f)
                lblCard.Visible = true;
            float fontScale = 0.8f + 0.2f * scaleX;
            lblCard.Font = new Font("Segoe UI", 26 * fontScale, FontStyle.Bold);
        }
        private void SlideCard(int direction)
        {
            if (isSliding || isFlipping) return;

            int nextIndex = currentIndex + direction;
            if (nextIndex < 0 || nextIndex >= cards.Count) return;

            currentIndex = nextIndex;
            isFront = true;
            isSliding = true;
            slideProgress = 0f;

            Control parent = panelCard.Parent;

            slideTargetX = (parent.ClientSize.Width - panelCard.Width) / 2;

            // Card bắt đầu ngoài màn hình
            panelCard.Left = slideTargetX + direction * panelCard.Width;
            slideStartX = panelCard.Left;

            ShowCard();
            UpdateButtonState();

            slideTimer.Interval = 16;
            slideTimer.Start();
        }
        private void UpdateButtonState()
        {
            btnNext.Enabled = currentIndex < cards.Count - 1;
            btnPrev.Enabled = currentIndex > 0;
        }

        public class Flashcard
        {
            public string Question { get; set; }
            public string Answer { get; set; }

            public Flashcard(string q, string a)
            {
                Question = q;
                Answer = a;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SlideCard(1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SlideCard(-1);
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

        private void frmFlashCard_Paint(object sender, PaintEventArgs e)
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
        private void panelCard_Resize(object sender, EventArgs e)
        {
            CenterPanelCard();
        }
    }
}
