using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GiaoDienChinh;
using Guna.UI2.WinForms;

namespace GiaoDienChinh
{
    public partial class NutKetQuaOnTap : UserControl
    {
        public KetQuaOnTapModel Data { get; private set; }

        // Thêm property để truy cập button
        public Guna2Button BtnNoiDung { get; private set; }  // Chỉ có getter

        public NutKetQuaOnTap(KetQuaOnTapModel model)
        {
            InitializeComponent();
            Data = model;
            Height = 90;
            Margin = new Padding(10);

            // GÁN GIÁ TRỊ cho BtnNoiDung
            BtnNoiDung = btnNoiDung;

            btnNoiDung.Text =
                $"✅ Đúng: {model.SoDung}    ❌ Sai: {model.SoSai}\n🕒 {model.ThoiDiem:dd/MM/yyyy HH:mm}";
        }
    }
}
