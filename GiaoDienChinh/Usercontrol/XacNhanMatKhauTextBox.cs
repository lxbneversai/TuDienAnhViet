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
    public partial class XacNhanMatKhauTextBox : UserControl
    {
        public XacNhanMatKhauTextBox()
        {
            InitializeComponent();
        }
        public string getText//ham lay text cua txtXacNhanMatKhau
        {
            get { return txtXacNhanMatKhau.Text; }
            set
            {
                txtXacNhanMatKhau.Text = value;
                txtXacNhanMatKhau_Leave(null, EventArgs.Empty);//goi su kien
            }
        }
        private void txtXacNhanMatKhau_Enter(object sender, EventArgs e)
        {
            if (txtXacNhanMatKhau.Text == "Xác nhận mật khẩu")
            {
                txtXacNhanMatKhau.Text = "";
                if (btnHide.Visible == true)
                {
                    txtXacNhanMatKhau.PasswordChar = '*';
                }
                else
                {
                    txtXacNhanMatKhau.PasswordChar = '\0';
                }
                txtXacNhanMatKhau.ForeColor = Color.Black;
            }
        }
        private void txtXacNhanMatKhau_Leave(object sender, EventArgs e)
        {
            if (txtXacNhanMatKhau.Text == "")
            {
                txtXacNhanMatKhau.Text = "Xác nhận mật khẩu";
                txtXacNhanMatKhau.PasswordChar = '\0';
                txtXacNhanMatKhau.ForeColor = Color.Gray;
            }
        }
        private void txtXacNhanMatKhau_KeyPress(object sender, KeyPressEventArgs e)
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
            txtXacNhanMatKhau.PasswordChar = '\0';
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            btnShow.Visible = false;
            btnHide.Visible = true;
            txtXacNhanMatKhau.PasswordChar = '*';
        }
    }
}
