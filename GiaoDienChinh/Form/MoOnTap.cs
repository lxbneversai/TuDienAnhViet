using System.Drawing.Drawing2D;
using System.Net.Http.Headers;
using System.Windows.Forms;
using GiaoDienChinh;
using Newtonsoft.Json.Linq;

namespace GiaoDienChinh
{
    public partial class frmMoOnTap : Form
    {
        public frmMoOnTap()
        {
            InitializeComponent();
            LoadNgonNgu();
            EnableDoubleBuffer(flpLichSuOnTap);

            EnableDoubleBuffer(pnlBieuDoDung);
            EnableDoubleBuffer(pnlBieuDoSai);

            EnableDoubleBuffer(pnlBieuDoTron);
        }
        private string currentLanguage = Properties.Settings.Default.CurrentLanguage;
        private void LoadNgonNgu()
        {

            if (currentLanguage == "en-US")
            {
                lblTieuDe.Text = "Review";
                label1.Text = "Quiz results";
                lblThoiDiem.Text = "Time";
                btnLamLai.Text = "Try again";
                btnBatDauLamBai.Text = "Start";
            }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            pnlFormCon.Controls.Clear();
            frmOnTap f = new frmOnTap();
            f.TopLevel = false;
            pnlFormCon.Controls.Add(f);
            f.Dock = DockStyle.Fill;
            f.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }
        public bool LamLaiClick { get; set; }
        private void btnLamLai_Click(object sender, EventArgs e)
        {

            LamLaiClick = true;


            pnlFormCon.Controls.Clear();
            frmOnTap f = new frmOnTap(LamLaiClick);
            f.TopLevel = false;
            pnlFormCon.Controls.Add(f);
            f.Dock = DockStyle.Fill;
            f.Show();
            pnlFormCon.BringToFront();
            pnlFormCon.Visible = true;
        }
        public void pnlPaintGradient_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not Panel senderPanel) return;

            Panel Target = senderPanel;

            int w = Target.Width;
            int h = Target.Height;

            Rectangle rect = new Rectangle(0, 0, w, h);
            LinearGradientBrush brush = new LinearGradientBrush
            (
                rect,
                ColorTranslator.FromHtml("#0A1A3A"),
                ColorTranslator.FromHtml("#0F4C75"),
                LinearGradientMode.Vertical
            );

            e.Graphics.FillRectangle(brush, rect);
        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            this.Parent.Visible = false;
        }




















        //====================================================================================
        // Hiệu ứng chuyển màu nền panel khi active
        //====================================================================================
        Panel? activePanel = null;
        int progress = 0;



        Color startColor = Color.White;
        Color endColor = ColorTranslator.FromHtml("#9CCBFF"); // đậm hơn
        Color currentFadeColor = ColorTranslator.FromHtml("#9CCBFF");

        bool useCustomPaint = true;




        private void pnlCau_Paint(object sender, PaintEventArgs e)
        {
            if (Properties.Settings.Default.DarkMode)
            {
                int w = pnlMoOnTap.Width;
                int h = pnlMoOnTap.Height;

                Rectangle trect = new Rectangle(0, 0, w, h);
                LinearGradientBrush brush = new LinearGradientBrush
                (
                    trect,
                    ColorTranslator.FromHtml("#0A1A3A"), // màu trên (tối hơn)
                    ColorTranslator.FromHtml("#0F4C75"), // màu dưới (xanh tối)
                    LinearGradientMode.Vertical
                );

                e.Graphics.FillRectangle(brush, trect);
            }
            if (sender is not Panel pnl) return;

            Rectangle rect = pnl.ClientRectangle;

            // quét màu
            if (animState == PanelAnimState.Sweep)
            {
                using SolidBrush sbActive = new SolidBrush(endColor);
                e.Graphics.FillRectangle(sbActive, 0, 0, progress, rect.Height);
            }
            // phai màu
            else if (animState == PanelAnimState.Fade)
            {
                using SolidBrush sb = new SolidBrush(currentFadeColor);
                e.Graphics.FillRectangle(sb, rect);
            }
        }





        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            if (activePanel == null) return;

            if (animState == PanelAnimState.Sweep)
            {
                progress += 40;

                if (progress >= activePanel.Width)
                {
                    progress = activePanel.Width;

                    animState = PanelAnimState.Fade;
                    fadeStep = 0;

                    useCustomPaint = false; // <<< TẮT Paint
                    activePanel.BackColor = endColor; // màu bắt đầu fade

                    fadeFrom = endColor;
                    fadeTo = startColor;
                }

                activePanel.Invalidate();
            }
            else if (animState == PanelAnimState.Fade)
            {
                fadeStep++;

                float t = fadeStep / (float)FADE_MAX;
                currentFadeColor = LerpColor(fadeFrom, fadeTo, t);

                activePanel.Invalidate();

                if (fadeStep >= FADE_MAX)
                {
                    animState = PanelAnimState.None;
                    pnlKetQua.Visible = true;
                    flpLichSuOnTap.BringToFront();
                    btnBatDauLamBai.Visible = true;
                    btnBatDauLamBai.BringToFront();
                    colorTimer.Stop();
                }
            }
        }

        private void ActivatePanel(Panel pnl)
        {
            if (activePanel == pnl) return;

            activePanel?.Invalidate();

            activePanel = pnl;
            progress = 0;

            useCustomPaint = true; // <<< bật lại cho sweep
            animState = PanelAnimState.Sweep;

            colorTimer.Start();
            pnl.Invalidate();
        }



        private void pnlFormCon_VisibleChanged(object sender, EventArgs e)
        {
            LoadLichSuOnTap();
            ActivatePanel(pnlMoOnTap);
        }







        //====================================================================================
        // Hiệu ứng chuyển màu nền panel khi active
        //====================================================================================
        enum PanelAnimState
        {
            None,
            Sweep,
            Fade
        }

        PanelAnimState animState = PanelAnimState.None;

        int fadeStep = 0;
        const int FADE_MAX = 20;

        Color fadeFrom = ColorTranslator.FromHtml("#E3F2FD");
        Color fadeTo = Color.White;



        Color LerpColor(Color from, Color to, float t)
        {
            int r = (int)(from.R + (to.R - from.R) * t);
            int g = (int)(from.G + (to.G - from.G) * t);
            int b = (int)(from.B + (to.B - from.B) * t);
            return Color.FromArgb(r, g, b);
        }











        void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }



















        //====================================================================================
        // Load lịch sử ôn tập từ Supabase
        //====================================================================================

        // lưu model nào đc click
        public KetQuaOnTapModel model = new KetQuaOnTapModel();




        private async void LoadLichSuOnTap()
        {
            EnableDoubleBuffer(flpLichSuOnTap);
            flpLichSuOnTap.Controls.Clear();
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";


            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                long userID = Properties.Settings.Default.UserID;

                string url =
                    $"rest/v1/ketquaontap?user_id=eq.{userID}&order=thoidiem.desc";

                HttpResponseMessage response = await client.GetAsync(url);


                string json = await response.Content.ReadAsStringAsync();
                JArray data = JArray.Parse(json);


                // Xóa hết các item cũ
                flpLichSuOnTap.Controls.Clear();

                for (int i = 0; i < data.Count; i++)
                {
                    JObject item = (JObject)data[i];

                    int dung = item["soluongdung"]?.ToObject<int>() ?? 0;
                    int sai = item["soluongsai"]?.ToObject<int>() ?? 0;
                    DateTime time = item["thoidiem"]?.ToObject<DateTime>() ?? DateTime.Now;

                    KetQuaOnTapModel model = new KetQuaOnTapModel
                    {
                        SoDung = dung,
                        SoSai = sai,
                        ThoiDiem = time
                    };

                    NutKetQuaOnTap uiItem = new NutKetQuaOnTap(model);

                    // Gán sự kiện
                    uiItem.BtnNoiDung.Click += (sender, e) =>
                    {
                        KetQuaOnTapModel selectedModel = uiItem.Data;
                        this.model = selectedModel;



                        pnlBangThongSo.Visible = true;
                        pnlBangThongSo.Visible = false;
                        pnlBangThongSo.Visible = true;
                        pnlBangThongSo.BringToFront();
                        if(currentLanguage == "vi-VN")
                        {
                            lblThoiDiem.Text = $"Thời điểm: {selectedModel.ThoiDiem:dd/MM/yyyy HH:mm}";
                            lblSoCauDung.Text = $"Số câu đúng: {selectedModel.SoDung}";
                            lblSoCauSai.Text = $"Số câu sai: {selectedModel.SoSai}";

                            lblSoCauDungTron.Text = $"Số câu đúng: {selectedModel.SoDung}";
                            lblSoCauSaiTron.Text = $"Số câu sai: {selectedModel.SoSai}";
                        }
                        else
                        {
                            lblThoiDiem.Text = $"Time: {selectedModel.ThoiDiem:dd/MM/yyyy HH:mm}";
                            lblSoCauDung.Text = $"Correct: {selectedModel.SoDung}";
                            lblSoCauSai.Text = $"Incorrect: {selectedModel.SoSai}";

                            lblSoCauDungTron.Text = $"Correct: {selectedModel.SoDung}";
                            lblSoCauSaiTron.Text = $"Incorrect: {selectedModel.SoSai}";
                        }
                    };

                    flpLichSuOnTap.Controls.Add(uiItem);
                }
            }
        }










        private void btnTat_Click(object sender, EventArgs e)
        {
            pnlBangThongSo.Visible = false;
        }
        //====================================================================================
        // Xử lý hiệu ứng bảng thông số cột
        //====================================================================================
        int progressDung = 0;
        int progressSai = 0;


        private void BieuDoDung_Paint(object sender, PaintEventArgs e)
        {
            progressDung += 10;

            // Tính chiều cao cột đúng
            int heightDung = (int)((model.SoDung / (float)(model.SoDung + model.SoSai)) * pnlBieuDoDung.Height);
            if (progressDung >= heightDung)
            {
                progressDung = heightDung;
                BangThongSoDungTimer.Stop();
            }
            // Vẽ cột đúng
            e.Graphics.FillRectangle(Brushes.Green, 0, pnlBieuDoDung.Height - progressDung, pnlBieuDoDung.Width, progressDung);
        }
        private void pnlBieuDoSai_Paint(object sender, PaintEventArgs e)
        {
            progressSai += 10;

            // Tính chiều cao cột sai
            int heightSai = (int)((model.SoSai / (float)(model.SoDung + model.SoSai)) * pnlBieuDoDung.Height);
            if (progressSai >= heightSai)
            {
                progressSai = heightSai;
                BangThongSoSaiTimer.Stop();
            }
            // Vẽ cột sai
            e.Graphics.FillRectangle(Brushes.Red, 0, pnlBieuDoSai.Height - progressSai, pnlBieuDoSai.Width, progressSai);
        }

        private void pnlBangThongKeCot_VisibleChanged(object sender, EventArgs e)
        {
            progressDung = 0;
            progressSai = 0;
            BangThongSoDungTimer.Start();
            BangThongSoSaiTimer.Start();
        }

        private void BangThongSoDungTimer_Tick(object sender, EventArgs e)
        {
            pnlBieuDoDung.Invalidate();
        }

        private void BangThongSoSaiTimer_Tick(object sender, EventArgs e)
        {
            pnlBieuDoSai.Invalidate();
        }









        //====================================================================================
        // Xử lý bảng biểu đồ tròn
        //====================================================================================
        int sweepAngleDung = 0;
        int sweepAngleSai = 0;
        private void pnlBangThongKeTron_VisibleChanged(object sender, EventArgs e)
        {
            sweepAngleDung = 0;
            sweepAngleSai = 0;
            SweepTimer.Start();
        }
        private void pnlBieuDoTron_Paint(object sender, PaintEventArgs e)
        {
            if (model.SoDung + model.SoSai == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int total = model.SoDung + model.SoSai;

            float angleDung = model.SoDung * 360f / total;
            float angleSai = model.SoSai * 360f / total;

            Rectangle rect = new Rectangle(
                10,
                10,
                pnlBieuDoTron.Width - 20,
                pnlBieuDoTron.Height - 20
            );

            // Vẽ phần đúng
            g.FillPie(
                Brushes.Green,
                rect,
                0,
                Math.Min(sweepAngleDung, angleDung)
            );

            // Vẽ phần sai (bắt đầu sau đúng)
            if (sweepAngleDung >= angleDung)
            {
                g.FillPie(
                    Brushes.Red,
                    rect,
                    angleDung,
                    Math.Min(sweepAngleSai, angleSai)
                );
            }
        }

        private void SweepTimer_Tick(object sender, EventArgs e)
        {
            if (model.SoDung + model.SoSai == 0) return;

            float angleDungMax = model.SoDung * 360f / (model.SoDung + model.SoSai);
            float angleSaiMax = model.SoSai * 360f / (model.SoDung + model.SoSai);

            if (sweepAngleDung < angleDungMax)
            {
                sweepAngleDung += 5;
                if (sweepAngleDung > angleDungMax)
                    sweepAngleDung = (int)angleDungMax;
            }
            else if (sweepAngleSai < angleSaiMax)
            {
                sweepAngleSai += 5;
                if (sweepAngleSai > angleSaiMax)
                    sweepAngleSai = (int)angleSaiMax;
            }
            else
            {
                SweepTimer.Stop();
            }

            pnlBangThongKeTron.Invalidate();
        }





































        //====================================================================================
        // Xử lý nút hiện biểu đồ cột hay tròn 
        //====================================================================================
        private void btnBieuDoCot_Click(object sender, EventArgs e)
        {
            pnlBangThongKeCot.Visible = true;
            pnlBangThongKeCot.BringToFront();

            pnlBangThongKeTron.Visible = false;

        }

        private void btnBieuDoTron_Click(object sender, EventArgs e)
        {
            pnlBangThongKeTron.Visible = true;
            pnlBangThongKeTron.BringToFront();

            pnlBangThongKeCot.Visible = false;
        }

        private void frmMoOnTap_Paint(object sender, PaintEventArgs e)
        {
            if (Properties.Settings.Default.DarkMode)
            {
                int w = this.Width;
                int h = this.Height;

                Rectangle rect = new Rectangle(0, 0, w, h);
                LinearGradientBrush brush = new LinearGradientBrush
                (
                    rect,
                    ColorTranslator.FromHtml("#0A1A3A"), // màu trên (tối hơn)
                    ColorTranslator.FromHtml("#0F4C75"), // màu dưới (xanh tối)
                    LinearGradientMode.Vertical
                );

                e.Graphics.FillRectangle(brush, rect);
            }
        }
    }
}
