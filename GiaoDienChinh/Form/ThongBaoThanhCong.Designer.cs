namespace GiaoDienChinh
{
    partial class frmThongBaoTC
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            lblThongBao = new Label();
            lblPhu = new Label();
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            btnOk = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.check;
            pictureBox1.Location = new Point(282, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(71, 63);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblThongBao.Location = new Point(-2, 133);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(633, 41);
            lblThongBao.TabIndex = 1;
            lblThongBao.Text = "Đăng nhập thành công";
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhu
            // 
            lblPhu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblPhu.ForeColor = Color.Gray;
            lblPhu.Location = new Point(-2, 198);
            lblPhu.Name = "lblPhu";
            lblPhu.Size = new Size(633, 28);
            lblPhu.TabIndex = 3;
            lblPhu.Text = "Welcome!!";
            lblPhu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // guna2BorderlessForm1
            // 
            guna2BorderlessForm1.AnimateWindow = true;
            guna2BorderlessForm1.BorderRadius = 40;
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // btnOk
            // 
            btnOk.BackColor = Color.Transparent;
            btnOk.BorderRadius = 10;
            btnOk.CustomizableEdges = customizableEdges1;
            btnOk.DisabledState.BorderColor = Color.DarkGray;
            btnOk.DisabledState.CustomBorderColor = Color.DarkGray;
            btnOk.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnOk.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnOk.FillColor = Color.FromArgb(0, 192, 0);
            btnOk.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(262, 245);
            btnOk.Name = "btnOk";
            btnOk.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnOk.Size = new Size(105, 48);
            btnOk.TabIndex = 4;
            btnOk.Text = "OK";
            btnOk.Click += btnOk_Click;
            // 
            // frmThongBaoTC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(632, 323);
            Controls.Add(btnOk);
            Controls.Add(lblPhu);
            Controls.Add(lblThongBao);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            MinimizeBox = false;
            Name = "frmThongBaoTC";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông báo";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblThongBao;
        private Label lblPhu;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Button btnOk;
    }
}