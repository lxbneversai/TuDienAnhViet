namespace GiaoDienChinh
{
    partial class XacNhanMatKhauTextBox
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
            txtXacNhanMatKhau = new TextBox();
            btnHide = new Button();
            btnShow = new Button();
            SuspendLayout();
            // 
            // txtXacNhanMatKhau
            // 
            txtXacNhanMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtXacNhanMatKhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtXacNhanMatKhau.ForeColor = Color.Gray;
            txtXacNhanMatKhau.Location = new Point(0, 0);
            txtXacNhanMatKhau.Multiline = true;
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.Size = new Size(288, 42);
            txtXacNhanMatKhau.TabIndex = 3;
            txtXacNhanMatKhau.Text = "Xác nhận mật khẩu";
            txtXacNhanMatKhau.Enter += txtXacNhanMatKhau_Enter;
            txtXacNhanMatKhau.KeyPress += txtXacNhanMatKhau_KeyPress;
            txtXacNhanMatKhau.Leave += txtXacNhanMatKhau_Leave;
            // 
            // btnHide
            // 
            btnHide.BackgroundImage = Properties.Resources.hide;
            btnHide.BackgroundImageLayout = ImageLayout.Stretch;
            btnHide.FlatAppearance.BorderSize = 0;
            btnHide.FlatStyle = FlatStyle.Flat;
            btnHide.Location = new Point(250, 3);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(35, 35);
            btnHide.TabIndex = 4;
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += btnHide_Click;
            // 
            // btnShow
            // 
            btnShow.BackgroundImage = Properties.Resources.show;
            btnShow.BackgroundImageLayout = ImageLayout.Stretch;
            btnShow.FlatAppearance.BorderSize = 0;
            btnShow.FlatStyle = FlatStyle.Flat;
            btnShow.Location = new Point(250, 3);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(35, 35);
            btnShow.TabIndex = 5;
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // XacNhanMatKhauTextBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(btnHide);
            Controls.Add(btnShow);
            Controls.Add(txtXacNhanMatKhau);
            Name = "XacNhanMatKhauTextBox";
            Size = new Size(288, 42);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtXacNhanMatKhau;
        private Button btnHide;
        private Button btnShow;
    }
}
