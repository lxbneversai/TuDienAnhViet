using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiaoDienChinh
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Kiểm tra trạng thái đăng nhập cục bộ
            if (Properties.Settings.Default.DaDangNhap)
            {
                Application.Run(new frmGiaoDien());   
            }
            else
            {
                using (frmDangNhap dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() == DialogResult.OK)
                    {
                        // Khi đăng nhập thành công, lưu trạng thái
                        Properties.Settings.Default.DaDangNhap = true;
                        Properties.Settings.Default.Save();

                        Application.Run(new frmGiaoDien());
                    }
                }
            }
        }
    }
}
