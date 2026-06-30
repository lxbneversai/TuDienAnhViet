namespace GiaoDienChinh
{
    partial class MatKhauTextBox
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
            btnHide = new Button();
            txtMatKhau = new TextBox();
            btnShow = new Button();
            SuspendLayout();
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
            btnHide.TabIndex = 1;
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += btnHide_Click;
            // 
            // txtMatKhau
            // 
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMatKhau.ForeColor = Color.Gray;
            txtMatKhau.Location = new Point(0, 0);
            txtMatKhau.Multiline = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(288, 42);
            txtMatKhau.TabIndex = 2;
            txtMatKhau.Text = "Mật khẩu";
            txtMatKhau.Enter += txtMatKhau_Enter;
            txtMatKhau.KeyPress += txtMatKhau_KeyPress;
            txtMatKhau.Leave += txtMatKhau_Leave;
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
            btnShow.TabIndex = 1;
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // MatKhauTextBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            Controls.Add(btnHide);
            Controls.Add(btnShow);
            Controls.Add(txtMatKhau);
            Name = "MatKhauTextBox";
            Size = new Size(288, 42);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnHide;
        private TextBox txtMatKhau;
        private Button btnShow;
    }
}
