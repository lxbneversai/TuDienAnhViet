namespace GiaoDienChinh
{
    partial class frmGioiThieu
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGioiThieu));
            pnlTieuDe = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            btnThoat = new Guna.UI2.WinForms.Guna2Button();
            lblTieuDe = new Label();
            label1 = new Label();
            pnlTieuDe.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTieuDe
            // 
            pnlTieuDe.Controls.Add(btnThoat);
            pnlTieuDe.Controls.Add(lblTieuDe);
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
            pnlTieuDe.TabIndex = 34;
            pnlTieuDe.Paint += pnlTieuDe_Paint;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.Transparent;
            btnThoat.BorderRadius = 10;
            btnThoat.CustomizableEdges = customizableEdges1;
            btnThoat.DisabledState.BorderColor = Color.DarkGray;
            btnThoat.DisabledState.CustomBorderColor = Color.DarkGray;
            btnThoat.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnThoat.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnThoat.FillColor = Color.Transparent;
            btnThoat.Font = new Font("Segoe UI", 9F);
            btnThoat.ForeColor = Color.White;
            btnThoat.Image = Properties.Resources.left__1_;
            btnThoat.ImageSize = new Size(30, 30);
            btnThoat.Location = new Point(0, 0);
            btnThoat.Name = "btnThoat";
            btnThoat.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnThoat.Size = new Size(76, 70);
            btnThoat.TabIndex = 6;
            btnThoat.Click += btnThoat_Click;
            btnThoat.MouseEnter += btnThoat_MouseEnter;
            btnThoat.MouseLeave += btnThoat_MouseLeave;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(82, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(301, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Giới thiệu từ điển";
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(70, 102);
            label1.Name = "label1";
            label1.Size = new Size(1336, 749);
            label1.TabIndex = 35;
            label1.Text = resources.GetString("label1.Text");
            // 
            // frmGioiThieu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1500, 950);
            Controls.Add(label1);
            Controls.Add(pnlTieuDe);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmGioiThieu";
            Text = "GioiThieu";
            Paint += frmGioiThieu_Paint;
            pnlTieuDe.ResumeLayout(false);
            pnlTieuDe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlTieuDe;
        private Guna.UI2.WinForms.Guna2Button btnThoat;
        private Label lblTieuDe;
        private Label label1;
    }
}