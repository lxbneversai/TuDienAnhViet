namespace GiaoDienChinh
{
    partial class DichVanBan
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            labelAnh = new Label();
            labelViet = new Label();
            txtResult = new TextBox();
            pcTransleA_V = new PictureBox();
            picKeyBoard = new PictureBox();
            lblCount = new Label();
            btnLeft = new Guna.UI2.WinForms.Guna2Button();
            lblTieuDe = new Label();
            btnTranslate = new Guna.UI2.WinForms.Guna2Button();
            txtInput = new TextBox();
            pnlTieuDe = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            plAnh = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            plViet = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            ((System.ComponentModel.ISupportInitialize)pcTransleA_V).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picKeyBoard).BeginInit();
            pnlTieuDe.SuspendLayout();
            plAnh.SuspendLayout();
            plViet.SuspendLayout();
            SuspendLayout();
            // 
            // labelAnh
            // 
            labelAnh.AutoSize = true;
            labelAnh.BackColor = Color.Transparent;
            labelAnh.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAnh.ForeColor = Color.White;
            labelAnh.Location = new Point(3, 0);
            labelAnh.Name = "labelAnh";
            labelAnh.Size = new Size(75, 41);
            labelAnh.TabIndex = 8;
            labelAnh.Text = "Anh";
            // 
            // labelViet
            // 
            labelViet.AutoSize = true;
            labelViet.BackColor = Color.Transparent;
            labelViet.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelViet.ForeColor = Color.White;
            labelViet.Location = new Point(0, 0);
            labelViet.Name = "labelViet";
            labelViet.Size = new Size(75, 41);
            labelViet.TabIndex = 8;
            labelViet.Text = "Việt";
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.White;
            txtResult.BorderStyle = BorderStyle.FixedSingle;
            txtResult.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResult.Location = new Point(887, 223);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(480, 480);
            txtResult.TabIndex = 6;
            // 
            // pcTransleA_V
            // 
            pcTransleA_V.BackColor = Color.Transparent;
            pcTransleA_V.Image = Properties.Resources.icons8_arrow_50__1_;
            pcTransleA_V.Location = new Point(678, 341);
            pcTransleA_V.Name = "pcTransleA_V";
            pcTransleA_V.Size = new Size(100, 100);
            pcTransleA_V.SizeMode = PictureBoxSizeMode.StretchImage;
            pcTransleA_V.TabIndex = 13;
            pcTransleA_V.TabStop = false;
            // 
            // picKeyBoard
            // 
            picKeyBoard.BackColor = Color.Transparent;
            picKeyBoard.Image = Properties.Resources.icons8_keyboard_24;
            picKeyBoard.Location = new Point(355, 709);
            picKeyBoard.Name = "picKeyBoard";
            picKeyBoard.Size = new Size(40, 40);
            picKeyBoard.SizeMode = PictureBoxSizeMode.StretchImage;
            picKeyBoard.TabIndex = 14;
            picKeyBoard.TabStop = false;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.BackColor = Color.Transparent;
            lblCount.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.ForeColor = Color.Black;
            lblCount.Location = new Point(401, 709);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(163, 31);
            lblCount.TabIndex = 16;
            lblCount.Text = "Số ký tự: 0/500";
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
            lblTieuDe.Location = new Point(93, 10);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(230, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Dịch Văn Bản";
            // 
            // btnTranslate
            // 
            btnTranslate.BackColor = Color.Transparent;
            btnTranslate.BorderRadius = 10;
            btnTranslate.CustomizableEdges = customizableEdges3;
            btnTranslate.DisabledState.BorderColor = Color.DarkGray;
            btnTranslate.DisabledState.CustomBorderColor = Color.DarkGray;
            btnTranslate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnTranslate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnTranslate.FillColor = Color.Navy;
            btnTranslate.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTranslate.ForeColor = Color.White;
            btnTranslate.Location = new Point(105, 709);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnTranslate.Size = new Size(213, 40);
            btnTranslate.TabIndex = 26;
            btnTranslate.Text = "Dịch ";
            btnTranslate.Click += btnTranslate_Click;
            // 
            // txtInput
            // 
            txtInput.BackColor = Color.White;
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            txtInput.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInput.Location = new Point(105, 223);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(480, 480);
            txtInput.TabIndex = 27;
            txtInput.TextChanged += txtInput_TextChanged_1;
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(btnLeft);
            pnlTieuDe.CustomizableEdges = customizableEdges5;
            pnlTieuDe.FillColor = Color.Navy;
            pnlTieuDe.FillColor2 = Color.Navy;
            pnlTieuDe.FillColor3 = Color.Navy;
            pnlTieuDe.FillColor4 = Color.Navy;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlTieuDe.ShadowDecoration.Depth = 10;
            pnlTieuDe.ShadowDecoration.Enabled = true;
            pnlTieuDe.ShadowDecoration.Shadow = new Padding(2, 2, 8, 8);
            pnlTieuDe.Size = new Size(1500, 70);
            pnlTieuDe.TabIndex = 28;
            pnlTieuDe.Paint += pnlTieuDe_Paint;
            // 
            // plAnh
            // 
            plAnh.BackColor = Color.Transparent;
            plAnh.BorderRadius = 10;
            plAnh.Controls.Add(labelAnh);
            plAnh.CustomizableEdges = customizableEdges7;
            plAnh.FillColor = Color.Navy;
            plAnh.FillColor2 = Color.Navy;
            plAnh.FillColor3 = Color.Navy;
            plAnh.FillColor4 = Color.Navy;
            plAnh.Location = new Point(104, 163);
            plAnh.Name = "plAnh";
            plAnh.ShadowDecoration.CustomizableEdges = customizableEdges8;
            plAnh.Size = new Size(481, 54);
            plAnh.TabIndex = 29;
            // 
            // plViet
            // 
            plViet.BackColor = Color.Transparent;
            plViet.BorderRadius = 10;
            plViet.Controls.Add(labelViet);
            plViet.CustomizableEdges = customizableEdges9;
            plViet.FillColor = Color.Navy;
            plViet.FillColor2 = Color.Navy;
            plViet.FillColor3 = Color.Navy;
            plViet.FillColor4 = Color.Navy;
            plViet.Location = new Point(886, 163);
            plViet.Name = "plViet";
            plViet.ShadowDecoration.CustomizableEdges = customizableEdges10;
            plViet.Size = new Size(481, 54);
            plViet.TabIndex = 29;
            // 
            // DichVanBan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1500, 950);
            Controls.Add(plViet);
            Controls.Add(plAnh);
            Controls.Add(pnlTieuDe);
            Controls.Add(txtInput);
            Controls.Add(btnTranslate);
            Controls.Add(picKeyBoard);
            Controls.Add(lblCount);
            Controls.Add(pcTransleA_V);
            Controls.Add(txtResult);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "DichVanBan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dịch Văn Bản";
            Load += DichVanBan_Load;
            Paint += DichVanBan_Paint;
            ((System.ComponentModel.ISupportInitialize)pcTransleA_V).EndInit();
            ((System.ComponentModel.ISupportInitialize)picKeyBoard).EndInit();
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            plAnh.ResumeLayout(false);
            plAnh.PerformLayout();
            plViet.ResumeLayout(false);
            plViet.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelAnh;
        private Label labelViet;
        private TextBox txtResult;
        private PictureBox pcTransleA_V;
        private PictureBox picKeyBoard;
        private Label lblCount;
        private Guna.UI2.WinForms.Guna2Button btnLeft;
        private Label lblTieuDe;
        private Guna.UI2.WinForms.Guna2Button btnTranslate;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private TextBox txtInput;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlTieuDe;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel plAnh;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel plViet;
    }
}