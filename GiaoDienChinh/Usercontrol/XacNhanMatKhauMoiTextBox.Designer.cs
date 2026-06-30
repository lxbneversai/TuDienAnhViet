namespace GiaoDienChinh
{
    partial class XacNhanMatKhauMoiTextBox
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMatKhau = new TextBox();
            btnHide = new Button();
            btnShow = new Button();
            SuspendLayout();
            // 
            // txtMatKhau
            // 
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMatKhau.ForeColor = Color.Gray;
            txtMatKhau.Location = new Point(0, 0);
            txtMatKhau.Multiline = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(591, 44);
            txtMatKhau.TabIndex = 4;
            txtMatKhau.Text = "Xác nhận mật khẩu mới";
            txtMatKhau.Enter += txtMatKhau_Enter;
            txtMatKhau.Leave += txtMatKhau_Leave;
            // 
            // btnHide
            // 
            btnHide.BackColor = Color.White;
            btnHide.BackgroundImage = Properties.Resources.hide;
            btnHide.BackgroundImageLayout = ImageLayout.Stretch;
            btnHide.FlatAppearance.BorderSize = 0;
            btnHide.FlatStyle = FlatStyle.Flat;
            btnHide.Location = new Point(548, 3);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(40, 37);
            btnHide.TabIndex = 5;
            btnHide.UseVisualStyleBackColor = false;
            btnHide.Click += btnHide_Click;
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.White;
            btnShow.BackgroundImage = Properties.Resources.show;
            btnShow.BackgroundImageLayout = ImageLayout.Stretch;
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Location = new Point(548, 4);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(40, 37);
            btnShow.TabIndex = 6;
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Visible = false;
            btnShow.Click += btnShow_Click;
            // 
            // XacNhanMatKhauMoiTextBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnHide);
            Controls.Add(btnShow);
            Controls.Add(txtMatKhau);
            Name = "XacNhanMatKhauMoiTextBox";
            Size = new Size(591, 44);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMatKhau;
        private Button btnHide;
        private Button btnShow;
    }
}
