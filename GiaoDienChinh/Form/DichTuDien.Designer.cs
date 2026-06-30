namespace GiaoDienChinh
{
    partial class DichTuDien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DichTuDien));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            picImage = new PictureBox();
            wmPlayer = new AxWMPLib.AxWindowsMediaPlayer();
            btnLeft = new Guna.UI2.WinForms.Guna2Button();
            lblTieuDe = new Label();
            pnlTieuDe = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            flpMeaning = new FlowLayoutPanel();
            flpWord = new FlowLayoutPanel();
            flpPhonetic = new FlowLayoutPanel();
            btnSpeak = new Guna.UI2.WinForms.Guna2Button();
            btnFavorite = new Guna.UI2.WinForms.Guna2Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)wmPlayer).BeginInit();
            pnlTieuDe.SuspendLayout();
            flpMeaning.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // picImage
            // 
            picImage.BackColor = Color.Transparent;
            picImage.Location = new Point(655, 82);
            picImage.Name = "picImage";
            picImage.Size = new Size(776, 564);
            picImage.SizeMode = PictureBoxSizeMode.Zoom;
            picImage.TabIndex = 20;
            picImage.TabStop = false;
            // 
            // wmPlayer
            // 
            wmPlayer.Enabled = true;
            wmPlayer.Location = new Point(1118, 725);
            wmPlayer.Name = "wmPlayer";
            wmPlayer.OcxState = (AxHost.State)resources.GetObject("wmPlayer.OcxState");
            wmPlayer.Size = new Size(288, 48);
            wmPlayer.TabIndex = 21;
            wmPlayer.Visible = false;
            // 
            // btnLeft
            // 
            btnLeft.BackColor = Color.Transparent;
            btnLeft.BorderRadius = 10;
            btnLeft.CustomizableEdges = customizableEdges1;
            btnLeft.DisabledState.BorderColor = Color.DarkGray;
            btnLeft.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLeft.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLeft.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLeft.FillColor = Color.Transparent;
            btnLeft.Font = new Font("Segoe UI", 9F);
            btnLeft.ForeColor = Color.White;
            btnLeft.Image = Properties.Resources.left__1_;
            btnLeft.ImageSize = new Size(30, 30);
            btnLeft.Location = new Point(0, 0);
            btnLeft.Name = "btnLeft";
            btnLeft.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLeft.Size = new Size(76, 70);
            btnLeft.TabIndex = 6;
            btnLeft.Click += btnLeft_Click;
            btnLeft.MouseEnter += btnLeft_MouseEnter;
            btnLeft.MouseLeave += btnLeft_MouseLeave;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(89, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(226, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Dịch Từ Điển";
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(btnLeft);
            pnlTieuDe.CustomizableEdges = customizableEdges3;
            pnlTieuDe.FillColor = Color.Navy;
            pnlTieuDe.FillColor2 = Color.Navy;
            pnlTieuDe.FillColor3 = Color.Navy;
            pnlTieuDe.FillColor4 = Color.Navy;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlTieuDe.ShadowDecoration.Depth = 10;
            pnlTieuDe.ShadowDecoration.Enabled = true;
            pnlTieuDe.ShadowDecoration.Shadow = new Padding(2, 2, 8, 8);
            pnlTieuDe.Size = new Size(1500, 70);
            pnlTieuDe.TabIndex = 25;
            pnlTieuDe.Paint += pnlTieuDe_Paint;
            // 
            // flpMeaning
            // 
            flpMeaning.BackColor = Color.Transparent;
            flpMeaning.Controls.Add(flpWord);
            flpMeaning.Controls.Add(flpPhonetic);
            flpMeaning.Location = new Point(33, 82);
            flpMeaning.Name = "flpMeaning";
            flpMeaning.Size = new Size(616, 564);
            flpMeaning.TabIndex = 23;
            flpMeaning.WrapContents = false;
            // 
            // flpWord
            // 
            flpWord.Location = new Point(3, 3);
            flpWord.Name = "flpWord";
            flpWord.Size = new Size(613, 53);
            flpWord.TabIndex = 0;
            flpWord.WrapContents = false;
            // 
            // flpPhonetic
            // 
            flpPhonetic.Location = new Point(622, 3);
            flpPhonetic.Name = "flpPhonetic";
            flpPhonetic.Size = new Size(597, 53);
            flpPhonetic.TabIndex = 1;
            // 
            // btnSpeak
            // 
            btnSpeak.BackColor = Color.Transparent;
            btnSpeak.BorderRadius = 10;
            btnSpeak.CustomizableEdges = customizableEdges5;
            btnSpeak.DisabledState.BorderColor = Color.DarkGray;
            btnSpeak.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSpeak.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSpeak.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSpeak.FillColor = Color.Transparent;
            btnSpeak.Font = new Font("Segoe UI", 9F);
            btnSpeak.ForeColor = Color.White;
            btnSpeak.Image = Properties.Resources.volume;
            btnSpeak.ImageSize = new Size(35, 35);
            btnSpeak.Location = new Point(312, 39);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnSpeak.Size = new Size(40, 40);
            btnSpeak.TabIndex = 24;
            btnSpeak.Click += pcSpeak_Click;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.Transparent;
            btnFavorite.BorderRadius = 10;
            btnFavorite.CustomizableEdges = customizableEdges7;
            btnFavorite.DisabledState.BorderColor = Color.DarkGray;
            btnFavorite.DisabledState.CustomBorderColor = Color.DarkGray;
            btnFavorite.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnFavorite.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnFavorite.FillColor = Color.Transparent;
            btnFavorite.Font = new Font("Segoe UI", 9F);
            btnFavorite.ForeColor = Color.White;
            btnFavorite.Image = Properties.Resources.icons8_star_50;
            btnFavorite.ImageSize = new Size(35, 35);
            btnFavorite.Location = new Point(435, 25);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnFavorite.Size = new Size(40, 40);
            btnFavorite.TabIndex = 24;
            btnFavorite.Click += picSaveFavorite_Click;
            btnFavorite.Paint += btnFavorite_Paint;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.White;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(wmPlayer);
            panel1.Controls.Add(picImage);
            panel1.Controls.Add(flpMeaning);
            panel1.Location = new Point(0, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(1500, 880);
            panel1.TabIndex = 7;
            // 
            // DichTuDien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1500, 950);
            Controls.Add(panel1);
            Controls.Add(pnlTieuDe);
            Controls.Add(btnFavorite);
            Controls.Add(btnSpeak);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DichTuDien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DichTuDien";
            Load += DichTuDien_Load;
            ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)wmPlayer).EndInit();
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            flpMeaning.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private PictureBox picImage;
        private AxWMPLib.AxWindowsMediaPlayer wmPlayer;
        private Guna.UI2.WinForms.Guna2Button btnLeft;
        private Label lblTieuDe;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlTieuDe;
        private FlowLayoutPanel flpMeaning;
        private FlowLayoutPanel flpWord;
        private FlowLayoutPanel flpPhonetic;
        private Guna.UI2.WinForms.Guna2Button btnFavorite;
        private Guna.UI2.WinForms.Guna2Button btnSpeak;
        private Panel panel1;
    }
}