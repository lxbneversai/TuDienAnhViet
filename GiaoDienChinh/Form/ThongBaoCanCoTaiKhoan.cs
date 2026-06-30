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
    public partial class frmThongBaoCCTK : Form
    {
        public frmThongBaoCCTK()
        {
            InitializeComponent();
            btnDangNhap.FillColor = ColorTranslator.FromHtml("#0A1A3A");
            this.BackColor = ColorTranslator.FromHtml("#FAFAFA");
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.DaDangNhap = false;
            Properties.Settings.Default.Save();
            Properties.Settings.Default.UserID = 0;
            Properties.Settings.Default.Save();
            frmDangNhap dangNhap = new frmDangNhap();
            dangNhap.Show();
            FORM.form.Hide();
            this.Close();
        }
    }
}
