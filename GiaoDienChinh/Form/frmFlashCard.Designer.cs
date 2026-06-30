namespace GiaoDienChinh
{
    partial class frmFlashCard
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
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlTieuDe = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTieuDe = new Label();
            btnTrolai = new Guna.UI2.WinForms.Guna2Button();
            lblCardIndex = new Label();
            flipTimer = new System.Windows.Forms.Timer(components);
            slideTimer = new System.Windows.Forms.Timer(components);
            panelCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblCard = new Label();
            btnPrev = new Guna.UI2.WinForms.Guna2Button();
            btnNext = new Guna.UI2.WinForms.Guna2Button();
            pnlTieuDe.SuspendLayout();
            panelCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.BackColor = Color.White;
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(btnTrolai);
            pnlTieuDe.CustomizableEdges = customizableEdges3;
            pnlTieuDe.FillColor = Color.Navy;
            pnlTieuDe.FillColor2 = Color.Navy;
            pnlTieuDe.FillColor3 = Color.Navy;
            pnlTieuDe.FillColor4 = Color.Navy;
            pnlTieuDe.Location = new Point(-4, -3);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlTieuDe.ShadowDecoration.Depth = 10;
            pnlTieuDe.ShadowDecoration.Enabled = true;
            pnlTieuDe.ShadowDecoration.Shadow = new Padding(2, 2, 8, 8);
            pnlTieuDe.Size = new Size(1512, 74);
            pnlTieuDe.TabIndex = 32;
            pnlTieuDe.Paint += guna2CustomGradientPanel1_Paint;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(82, 14);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(170, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Flashcard";
            // 
            // btnTrolai
            // 
            btnTrolai.BackColor = Color.Transparent;
            btnTrolai.BorderRadius = 10;
            btnTrolai.CustomizableEdges = customizableEdges1;
            btnTrolai.DisabledState.BorderColor = Color.DarkGray;
            btnTrolai.DisabledState.CustomBorderColor = Color.DarkGray;
            btnTrolai.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnTrolai.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnTrolai.FillColor = Color.Transparent;
            btnTrolai.Font = new Font("Segoe UI", 9F);
            btnTrolai.ForeColor = Color.White;
            btnTrolai.HoverState.FillColor = Color.FromArgb(192, 0, 0);
            btnTrolai.Image = Properties.Resources.left__1_;
            btnTrolai.ImageSize = new Size(30, 30);
            btnTrolai.Location = new Point(0, 0);
            btnTrolai.Name = "btnTrolai";
            btnTrolai.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnTrolai.Size = new Size(76, 70);
            btnTrolai.TabIndex = 6;
            btnTrolai.Click += btnTroLai_Click;
            // 
            // lblCardIndex
            // 
            lblCardIndex.AutoSize = true;
            lblCardIndex.BackColor = Color.Transparent;
            lblCardIndex.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCardIndex.Location = new Point(713, 673);
            lblCardIndex.Name = "lblCardIndex";
            lblCardIndex.Size = new Size(91, 38);
            lblCardIndex.TabIndex = 3;
            lblCardIndex.Text = "label1";
            // 
            // flipTimer
            // 
            flipTimer.Interval = 15;
            flipTimer.Tick += flipTimer_Tick;
            // 
            // slideTimer
            // 
            slideTimer.Interval = 15;
            slideTimer.Tick += slideTimer_Tick;
            // 
            // panelCard
            // 
            panelCard.Anchor = AnchorStyles.None;
            panelCard.BackColor = Color.Transparent;
            panelCard.BorderRadius = 10;
            panelCard.Controls.Add(lblCard);
            panelCard.CustomizableEdges = customizableEdges5;
            panelCard.FillColor = Color.Navy;
            panelCard.FillColor2 = Color.Navy;
            panelCard.FillColor3 = Color.Navy;
            panelCard.FillColor4 = Color.Navy;
            panelCard.Location = new Point(420, 225);
            panelCard.Name = "panelCard";
            panelCard.ShadowDecoration.CustomizableEdges = customizableEdges6;
            panelCard.ShadowDecoration.Depth = 10;
            panelCard.ShadowDecoration.Shadow = new Padding(2, 2, 8, 8);
            panelCard.Size = new Size(697, 418);
            panelCard.TabIndex = 33;
            panelCard.Click += panelCard_Click;
            panelCard.Resize += panelCard_Resize;
            // 
            // lblCard
            // 
            lblCard.AutoSize = true;
            lblCard.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCard.ForeColor = Color.White;
            lblCard.Location = new Point(157, 96);
            lblCard.Name = "lblCard";
            lblCard.Size = new Size(151, 60);
            lblCard.TabIndex = 0;
            lblCard.Text = "label1";
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.Transparent;
            btnPrev.BorderRadius = 10;
            btnPrev.CustomizableEdges = customizableEdges7;
            btnPrev.DisabledState.BorderColor = Color.DarkGray;
            btnPrev.DisabledState.CustomBorderColor = Color.DarkGray;
            btnPrev.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnPrev.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnPrev.FillColor = Color.Navy;
            btnPrev.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnPrev.ForeColor = Color.White;
            btnPrev.Location = new Point(423, 649);
            btnPrev.Name = "btnPrev";
            btnPrev.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnPrev.Size = new Size(124, 73);
            btnPrev.TabIndex = 34;
            btnPrev.Text = "Prev";
            btnPrev.Click += button1_Click;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.BorderRadius = 10;
            btnNext.CustomizableEdges = customizableEdges9;
            btnNext.DisabledState.BorderColor = Color.DarkGray;
            btnNext.DisabledState.CustomBorderColor = Color.DarkGray;
            btnNext.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnNext.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnNext.FillColor = Color.Navy;
            btnNext.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(993, 649);
            btnNext.Name = "btnNext";
            btnNext.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnNext.Size = new Size(124, 73);
            btnNext.TabIndex = 34;
            btnNext.Text = "Next";
            btnNext.Click += button2_Click;
            // 
            // frmFlashCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1500, 950);
            Controls.Add(btnNext);
            Controls.Add(btnPrev);
            Controls.Add(panelCard);
            Controls.Add(lblCardIndex);
            Controls.Add(pnlTieuDe);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "frmFlashCard";
            Text = "frmFlashCard";
            Load += frmFlashCard_Load;
            Paint += frmFlashCard_Paint;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlTieuDe;
        private Label lblTieuDe;
        private Guna.UI2.WinForms.Guna2Button btnTrolai;
        private System.Windows.Forms.Timer flipTimer;
        private System.Windows.Forms.Timer slideTimer;
        private Label lblCardIndex;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelCard;
        private Label lblCard;
        private Guna.UI2.WinForms.Guna2Button btnPrev;
        private Guna.UI2.WinForms.Guna2Button btnNext;
    }
}