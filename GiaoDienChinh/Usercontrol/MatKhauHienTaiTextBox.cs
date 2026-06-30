using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    public partial class ucMatKhauHienTai : UserControl
    {
        public ucMatKhauHienTai()
        {
            InitializeComponent();
        }
        private string currentLanguage = Properties.Settings.Default.CurrentLanguage;
        public string getText//ham lay text cua txtMatKhau
        {
            get { return txtMatKhau.Text; }
            set
            {
                txtMatKhau.Text = value;
                txtMatKhau_Leave(null, EventArgs.Empty);//goi su kien
            }
        }
        public int getLength//lay do dai text
        {
            get { return txtMatKhau.Text.Length; }
        }
        private void txtMatKhau_Enter(object sender, EventArgs e)
        {
            if (txtMatKhau.Text == "Mật khẩu hiện tại" || txtMatKhau.Text == "Current password")
            {
                txtMatKhau.Text = "";
                if (btnHide.Visible == true)
                {
                    txtMatKhau.PasswordChar = '*';
                }
                else
                {
                    txtMatKhau.PasswordChar = '\0';
                }
                txtMatKhau.ForeColor = Color.Black;
            }
        }
        private void txtMatKhau_Leave(object sender, EventArgs e)
        {
            if (txtMatKhau.Text == "")
            {
                if(currentLanguage == "vi-VN")
                {
                    txtMatKhau.Text = "Mật khẩu hiện tại";
                }
                else
                {
                    txtMatKhau.Text = "Current password";
                }
                    txtMatKhau.PasswordChar = '\0';
                txtMatKhau.ForeColor = Color.Gray;
            }
        }
        private void txtMatKhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            btnHide.Visible = false;
            btnShow.Visible = true;
            txtMatKhau.PasswordChar = '\0';
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            btnShow.Visible = false;
            btnHide.Visible = true;
            txtMatKhau.PasswordChar = '*';
        }
    }
}
