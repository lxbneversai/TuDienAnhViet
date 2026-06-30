using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    public partial class frmThongBaoTC : Form
    {
        public frmThongBaoTC(string text)
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#FAFAFA");
            lblThongBao.Text = text;
            if(text == "Đăng xuất thành công" || text == "Xóa tài khoản thành công" || text == "Logged out successfully" || text == "Account deleted successfully")
            {
                string currentLanguage = Properties.Settings.Default.CurrentLanguage;
                if(currentLanguage == "vi-VN")
                {
                    lblPhu.Text = "Chuyển tới phần đăng nhập";
                }
                else
                {
                    lblPhu.Text = "Back to login";
                }
            }
            else if(text == "Gửi phản hồi thành công" || text == "Feedback sent successfully")
            {
                lblPhu.Text = "";
            }
            else
            {
                lblPhu.Text = "Isn't this pretty!!";
            }
        }
        


        private void btnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
