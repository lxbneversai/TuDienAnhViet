using System;
using System.Drawing.Drawing2D;
using GiaoDienChinh;
using System.Net.Http.Headers;
using Guna.UI2.WinForms;
using Microsoft.VisualBasic.Devices;
using Newtonsoft.Json.Linq;
using static Guna.UI2.WinForms.Suite.Descriptions;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Media;
using System.Net;
using System.Web;
using WMPLib;


namespace GiaoDienChinh
{
    public partial class frmOnTap : Form
    {
        private frmMoOnTap _parentForm;
        private bool _isLamLai = false;
        public frmOnTap()
        {
            InitializeComponent();
            DoubleBufferedControl(pnlGrid);
            EnableDoubleBuffer(pnlBieuDoTron);
            EnableDoubleBuffer(pnlBieuDoDung);
            EnableDoubleBuffer(pnlBieuDoSai);

            cellSize = GetCellSize();

            int CountCell = rows * cols;
            Occupied = new bool[CountCell];
            WordOccupied = new string[CountCell];



            // khởi tạo các ShapeBlock
            InitializeShapeBlock();



            colorTimer.Interval = 15;
            colorTimer.Tick += ColorTimer_Tick;

            ActivatePanel(pnlCau1);

            pnlGrid.Visible = true;
            pnlGrid.BringToFront();


        }
        // Constructor 2: Có tham số để nhận flag từ form cha
        public frmOnTap(bool isLamLai) : this() // Gọi constructor 1
        {
            _isLamLai = isLamLai;
        }





        // kích hoạt DoubleBuffering cho Control để giảm nhấp nháy khi vẽ lại
        void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }


        private int GetCellSize()
        {
            int TempcellSize;
            if ((pnlGrid.Width / cols) * 14 < pnlGrid.Height)
                TempcellSize = pnlGrid.Width / cols;
            else
                TempcellSize = pnlGrid.Height / cols;
            return TempcellSize;
        }


        int cellSize;
        int rows = 7;
        int cols = 14;






        // rows * cols = 50 ô
        // map 50 ô, true: ô trống, false: ô đã có hình
        bool[] Available =
        {
            false,false,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true,
            true,true,true,true,true,true,true,true,true,true,true,true,true,true
        };

        bool[] Occupied;
        string[] WordOccupied;









        ShapeBlock? dragging = null;     // ? nghĩa là có thể null = không kéo gì
        bool isDragging = false;
        Point SnapPreview = new Point(-1, -1);   // (-1, -1) tránh việc vẽ preview khi dragging == null không kéo gì





















        //=============================================================================================
        // khởi tạo hình dạng (ShapeBlock)
        //=============================================================================================
        List<ShapeBlock> ShapeBlock = new List<ShapeBlock>();
        // (X,Y) X là chiều ngang (Col), Y là chiều dọc (Row)
        private void InitializeShapeBlock()
        {

            ShapeBlock.Add(new ShapeBlock(
                "L",                            // Tên hình L
                new List<Point>()               // Danh sách các ô cấu thành L
                {
                    new Point(0,0),
                    new Point(0,1),
                    new Point(0,2),
                    new Point(1,2),
                    new Point(2,1),
                    new Point(2,2),
                    new Point(2,3),
                    new Point(3,2)
                },
                Color.Red,
                new Point(cellSize * (0) + 20, (cellSize * (rows + 2) + 20)),              // Vị trí cuối cùng (LastPosition)
                new Point(cellSize * (0) + 20, (cellSize * (rows + 2) + 20)),              // Vị trí ban đầu (OriginalPosition)
                0,                               // Rotation
                new List<Point>()                // Danh sách các ô có từ
                {
                    new Point(0,1),
                    new Point(1,2)
                },
                new List<String>()
                {
                    "T",
                    "B"
                }
                ));


            ShapeBlock.Add(new ShapeBlock(
                "I",                            // Tên hình I
                new List<Point>()               // Danh sách các ô cấu thành I
                {
                    new Point(0,0),
                    new Point(1,0),
                    new Point(1,3),
                    new Point(2,0),
                    new Point(2,1),
                    new Point(2,2),
                    new Point(2,3),
                    new Point(3,0)
                },
                Color.Green,
                new Point(cellSize * (5) - 10, (cellSize * (rows + 2) + 20)),              // Vị trí cuối cùng (LastPosition)
                new Point(cellSize * (5) - 10, (cellSize * (rows + 2) + 20)),              // Vị trí ban đầu (OriginalPosition)
                0,                               // Rotation
                new List<Point>()                // Danh sách các ô có từ
                {
                    new Point(1,0),
                    new Point(2,0)
                },
                new List<String>()
                {
                    "C",
                    "A"
                }
                ));


            ShapeBlock.Add(new ShapeBlock(
                "U",                             // Tên hình U
                new List<Point>()                // Danh sách các ô cấu thành U
                {
                    new Point(0,0),
                    new Point(0,1),
                    new Point(1,1),
                    new Point(2,1),
                    new Point(2,0),
                    new Point(3,0)
                },
                Color.Blue,
                new Point(cellSize * (10) - 20, (cellSize * (rows + 2) + 20)),              // Vị trí cuối cùng (LastPosition)
                new Point(cellSize * (10) - 20, (cellSize * (rows + 2) + 20)),              // Vị trí ban đầu (OriginalPosition)
                0,                                // Rotation
                new List<Point>()                 // Danh sách các ô có từ
                {
                    new Point(0,1),
                    new Point(1,1),
                    new Point(2,1)
                },
                new List<String>()
                {
                    "E",
                    "F",
                    "G"
                }
                ));
        }














        //=============================================================================================
        // Vẽ lưới ô trên pnlGrid
        //=============================================================================================
        private void pnlGrid_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;



            // tô nền grid
            g.FillRectangle(Brushes.DarkGray, 0, 0, cols * cellSize, rows * cellSize);

            //vẽ grid
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    // biến đổi 2D (r,c) th 1D index
                    int index = r * cols + c;

                    // nếu Available[index] = true → vẽ ô xanh
                    if (Available[index])
                    {
                        // tô màu ô
                        g.FillRectangle(
                            Brushes.Wheat,
                            c * cellSize,       // X (toa độ X)
                            r * cellSize,       // Y (toa độ Y)
                            cellSize,           // Width
                            cellSize);          // Height
                        // kẻ viền ô (nếu true)
                        g.DrawRectangle(
                            Pens.Black,
                            c * cellSize,
                            r * cellSize,
                            cellSize,
                            cellSize);
                    }
                }
            }





            Pen pen = new Pen(Color.Black, 3);
            // tô nền shape
            g.FillRectangle(Brushes.LightGray, 0, cellSize * (rows + 2), cellSize * cols, cellSize * 4 + 40);
            g.DrawRectangle(pen, 0, cellSize * (rows + 2), cellSize * cols, cellSize * 4 + 40);

            // vẽ shape (có khả năng kéo thả) vì vẽ bằng LastPosition
            foreach (var shape in ShapeBlock)
            {


                // vẽ shape
                using (SolidBrush brush = new SolidBrush(shape.Color))
                {
                    foreach (var cell in shape.GetRotatedCells())
                    {
                        g.FillRectangle(
                            brush,
                            shape.LastPosition.X + cell.X * cellSize,
                            shape.LastPosition.Y + cell.Y * cellSize,
                            cellSize,
                            cellSize);

                        g.DrawRectangle(
                            Pens.Black,
                            shape.LastPosition.X + cell.X * cellSize,
                            shape.LastPosition.Y + cell.Y * cellSize,
                            cellSize,
                            cellSize);
                    }
                }




                Font font = new Font("Arial", 16, FontStyle.Bold);
                // Vẽ từ trong shape
                foreach (var wordcell in shape.GetRotatedWordCells())
                {
                    // tính vị trí pixel của ô từ
                    int wordCellX = shape.LastPosition.X + wordcell.X * cellSize;
                    int wordCellY = shape.LastPosition.Y + wordcell.Y * cellSize;


                    // vẽ chữ vào giữa ô
                    String word = shape.Words[shape.GetRotatedWordCells().IndexOf(wordcell)]; //lấy từ tương ứng với ô từ ví dụ ô từ thứ 2 thì lấy từ thứ 2
                    SizeF textSize = g.MeasureString(word, this.Font);
                    float textX = wordCellX + (cellSize - textSize.Width) / 2;                //vị trí X để vẽ chữ ví dụ ô từ có vị trí X = 100, cellSize = 60, textSize.Width = 20 thì textX = 100 + (60 - 20)/2 = 120 (vẽ chữ ở giữa ô)
                    float textY = wordCellY + (cellSize - textSize.Height) / 2;

                    g.DrawString(
                        word,               // chữ cần vẽ
                        font,          // font chữ
                        Brushes.Black,      // màu chữ
                        textX - 8,              // vị trí X để vẽ chữ
                        textY - 8);             // vị trí Y để vẽ chữ
                }





            }







            // ===============================
            // VẼ PREVIEW (bóng mờ) TRÊN GRID
            // ===============================
            if (dragging != null)
            {
                int gridX = 0, gridY = 0;
                GridPointCalculate(ref gridX, ref gridY);

                if (isDragging && dragging != null && SnapPreview.X >= 0 && CanPlaceShape(gridX, gridY))
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(120, dragging.Color)))
                    {
                        foreach (var cell in dragging.GetRotatedCells())
                        {
                            int x = (SnapPreview.X + cell.X) * cellSize;
                            int y = (SnapPreview.Y + cell.Y) * cellSize;

                            g.FillRectangle(b, x, y, cellSize, cellSize);
                            g.DrawRectangle(Pens.Black, x, y, cellSize, cellSize);
                        }
                    }
                }
            }




            if (highlightRect == null) return;

            using (Pen pen2 = new Pen(Color.Blue, 12))
            {
                e.Graphics.DrawRectangle(pen2, highlightRect.Value);
            }
        }
















        //=============================================================================================
        // kích hoạt DoubleBuffering cho Control để giảm nhấp nháy khi vẽ lại
        //=============================================================================================
        private void DoubleBufferedControl(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)
                .SetValue(c, true);
        }













        //=============================================================================================
        // Xử lý kéo thả ShapeBlock
        //=============================================================================================
        private void pnlGrid_MouseDown(object sender, MouseEventArgs e)
        {
            if (KhoaClick == true)
            {
                return;
            }


            foreach (var shape in ShapeBlock)
            {

                // kiểm tra chuột có nằm trong shape không băng cách kiểm tra từng cell
                var cells = shape.GetRotatedCells();

                foreach (var cell in cells)
                {
                    // vị trí pixel của cell này
                    int cellX = shape.LastPosition.X + cell.X * cellSize;
                    int cellY = shape.LastPosition.Y + cell.Y * cellSize;

                    Rectangle cellRect = new Rectangle(cellX, cellY, cellSize, cellSize);

                    if (cellRect.Contains(e.Location))
                    {
                        dragging = shape;
                        isDragging = true;

                        //tính toán vị trí lưới (gridX, gridY)
                        int gridX = 0, gridY = 0;
                        GridPointCalculate(ref gridX, ref gridY);
                        //câp nhật vị trí SnapPreview
                        SnapPreview = new Point(gridX, gridY);

                        UpdateOccupiedAndWordOccupied(gridX, gridY, false);


                        pnlGrid.Invalidate();
                        return;
                    }
                }

            }
        }

        private void pnlGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging || dragging == null) return;

            // kéo shape: góc trên-trái luôn theo chuột
            dragging.LastPosition = new Point(e.X, e.Y);



            // tính toán vị trí lưới (gridX, gridY)
            int gridX = 0, gridY = 0;
            GridPointCalculate(ref gridX, ref gridY);
            //câp nhật vị trí SnapPreview
            SnapPreview = new Point(gridX, gridY);



            pnlGrid.Invalidate();
        }



        private void pnlGrid_MouseUp(object sender, MouseEventArgs e)
        {
            if (dragging == null) return;

            // Lấy tọa độ chuột trong panel
            Point mouse = e.Location;



            // Nếu thả ngoài pnlGrid thì reset về vị trí ban đầu
            if (mouse.X < 0 || mouse.Y < 0 || mouse.X > cols * cellSize || mouse.Y > rows * cellSize)
            {
                dragging.LastPosition = dragging.OriginalPosition;                                  //dragging đang là shape đang kéo nên có thể gán giá trị mới cho LastPosition cho shape đó
                dragging.Rotation = 0;                                                              //reset xoay về 0
            }
            else
            {
                // tính toán vị trí lưới (gridX, gridY)
                int gridX = 0, gridY = 0;
                GridPointCalculate(ref gridX, ref gridY);


                if (!CanPlaceShape(gridX, gridY))
                {
                    // không thể đặt hình ở vị trí này, reset về vị trí ban đầu
                    dragging.LastPosition = dragging.OriginalPosition;
                    dragging.Rotation = 0;                                                              //reset xoay về 0
                    dragging = null;
                    isDragging = false;
                    pnlGrid.Invalidate();
                    return;
                }



                //update occupied
                UpdateOccupiedAndWordOccupied(gridX, gridY, true);



                dragging.LastPosition = new Point(gridX * cellSize, gridY * cellSize);
            }

            // Kết thúc kéo
            dragging = null;
            isDragging = false;
            pnlGrid.Invalidate();
        }
        private void GridPointCalculate(ref int gridX, ref int gridY)
        {
            // snap góc trên-trái vào ô
            gridX = dragging.LastPosition.X / cellSize;                                     // tính ô X (như tọa độ X = 1000 thì ô X = 1000/60 = 16)             //do nếu chưa đủ 60 thì vẫn là 0 vì int
            gridY = dragging.LastPosition.Y / cellSize;                                     // tính ô Y (như tọa độ Y = 150 thì ô Y = 150/60 = 2)
        }
        private bool CanPlaceShape(int gridX, int gridY)
        {
            foreach (var cell in dragging.GetRotatedCells())
            {
                int x = gridX + cell.X;
                int y = gridY + cell.Y;
                // kiểm tra nếu vượt quá lưới
                if (x < 0 || x >= cols || y < 0 || y >= rows)
                    return false;
                int index = y * cols + x;
                // kiểm tra nếu ô không trống
                if (!Available[index] || Occupied[index])
                    return false;
            }
            return true;
        }
        private void UpdateOccupiedAndWordOccupied(int gridX, int gridY, bool OccupiedValue)
        {
            //cập nhật lại mảng Occupied
            foreach (var cell in dragging.GetRotatedCells())
            {
                int gx = gridX + cell.X;                    // cộng vị trí lưới với vị trí ô trong shape để ra vị trí ô trên grid
                int gy = gridY + cell.Y;

                // bảo vệ khỏi out-of-range
                if (gx < 0 || gy < 0 || gx >= cols || gy >= rows)
                    continue;


                // cập nhật Occupied
                Occupied[gy * cols + gx] = OccupiedValue;
            }




            //cập nhật lại mảng WordOccupied
            foreach (var wordcell in dragging.GetRotatedWordCells())
            {
                int gx = gridX + wordcell.X;
                int gy = gridY + wordcell.Y;
                // bảo vệ khỏi out-of-range
                if (gx < 0 || gy < 0 || gx >= cols || gy >= rows)
                    continue;


                // cập nhật WordOccupied
                if (!OccupiedValue)
                    WordOccupied[gy * cols + gx] = "";                                        // nếu mouse down thì xóa từ ở ô đó
                else
                    WordOccupied[gy * cols + gx] = dragging.Words[dragging.GetRotatedWordCells().IndexOf(wordcell)]; ;          // nếu mouse up thì gán từ vào ô đó
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R && isDragging && dragging != null)
            {
                // xoay hình 90 độ
                dragging.Rotation = (dragging.Rotation + 1) % 4;


                int gridX = 0, gridY = 0;
                GridPointCalculate(ref gridX, ref gridY);
                SnapPreview = new Point(gridX, gridY);


                pnlGrid.Invalidate();
            }
        }






























        //=============================================================================================
        // Xử lý vẽ gradient
        //=============================================================================================
        private void pnlTieuDe_Paint(object sender, PaintEventArgs e)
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









        //=============================================================================================
        // Xử lý chuyển panel với hiệu ứng trượt
        //=============================================================================================
        private void btnCau1_Click(object sender, EventArgs e)
        {
            ActivatePanel(pnlCau1);

            pnlGrid.Visible = true;
            pnlGrid.BringToFront();


            if (pnlNopBai.Visible == true)
            {
                pnlNopBai.BringToFront();
            }



            pnlTracNghiem.Visible = false;
            pnlNghe.Visible = false;

        }

        private void btnCau2_Click(object sender, EventArgs e)
        {
            ActivatePanel(pnlCau2);

            pnlTracNghiem.Visible = true;
            pnlTracNghiem.BringToFront();


            if (pnlNopBai.Visible == true)
            {
                pnlNopBai.BringToFront();
            }



            pnlGrid.Visible = false;
            pnlNghe.Visible = false;
        }

        private void btnCau3_Click(object sender, EventArgs e)
        {
            ActivatePanel(pnlCau3);

            pnlNghe.Visible = true;
            pnlNghe.BringToFront();


            if (pnlNopBai.Visible == true)
            {
                pnlNopBai.BringToFront();
            }



            pnlGrid.Visible = false;
            pnlTracNghiem.Visible = false;
        }





        Panel? activePanel = null;
        int progress = 0;

        Color startColor = ColorTranslator.FromHtml("#FFFFFF"); // màu nền cũ
        Color endColor = ColorTranslator.FromHtml("#0F4C75"); // màu active




        private void pnlCau_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = pnl.ClientRectangle;
            int radius = 12; // chỉnh độ bo góc tại đây

            using (GraphicsPath roundPath = CreateRoundedRect(rect, radius))
            {
                e.Graphics.SetClip(roundPath);

                if (pnl != activePanel)
                {
                    using (SolidBrush sb = new SolidBrush(startColor))
                        e.Graphics.FillPath(sb, roundPath);
                    return;
                }

                // Phần đã quét
                Rectangle leftRect = new Rectangle(0, 0, progress, rect.Height);
                using (SolidBrush sb = new SolidBrush(endColor))
                    e.Graphics.FillRectangle(sb, leftRect);

                // Phần chưa quét
                Rectangle rightRect = new Rectangle(progress, 0, rect.Width - progress, rect.Height);
                using (SolidBrush sb = new SolidBrush(startColor))
                    e.Graphics.FillRectangle(sb, rightRect);
            }
        }

        GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);                 // TL
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);         // TR
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90); // BR
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);         // BL
            path.CloseFigure();

            return path;
        }
        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            if (activePanel == null) return;

            progress += 20;

            if (progress >= activePanel.Width)
            {
                progress = activePanel.Width;
                colorTimer.Stop();
            }

            activePanel.Invalidate(); // gọi Paint
        }
        private void ActivatePanel(Panel pnl)
        {
            if (activePanel == pnl) return;

            activePanel?.Invalidate(); // vẽ lại panel cũ

            activePanel = pnl;
            progress = 0;

            colorTimer.Start();
        }































































        //================================================================================================================================================================
        //TRẮC NGHIỆM
        //================================================================================================================================================================





        // Xử lý câu trắc nghiệm animation

        //đáp án của câu trắc nghiệm
        string selectedAnswerCau2 = "";
        string selectedAnswerCau3 = "";










        private void btnDapAnTracNghiem_Click(object sender, EventArgs e)
        {
            if (KhoaClick == true)
            {
                return;
            }




            btnDapAnATracNghiem.FillColor = Color.DodgerBlue;
            btnDapAnBTracNghiem.FillColor = Color.DodgerBlue;
            btnDapAnCTracNghiem.FillColor = Color.DodgerBlue;
            btnDapAnDTracNghiem.FillColor = Color.DodgerBlue;

            btnDapAnATracNghiem.ForeColor = Color.Black;
            btnDapAnBTracNghiem.ForeColor = Color.Black;
            btnDapAnCTracNghiem.ForeColor = Color.Black;
            btnDapAnDTracNghiem.ForeColor = Color.Black;



            Guna.UI2.WinForms.Guna2Button button = sender as Guna.UI2.WinForms.Guna2Button;


            button.FillColor = Color.Green;
            button.ForeColor = Color.White;

            selectedAnswerCau2 = button.Text;
        }
        private void btnDapAnNghe_Click(object sender, EventArgs e)
        {
            if (KhoaClick == true)
            {
                return;
            }




            btnDapAnANghe.FillColor = Color.DodgerBlue;
            btnDapAnBNghe.FillColor = Color.DodgerBlue;
            btnDapAnCNghe.FillColor = Color.DodgerBlue;
            btnDapAnDNghe.FillColor = Color.DodgerBlue;

            btnDapAnANghe.ForeColor = Color.Black;
            btnDapAnBNghe.ForeColor = Color.Black;
            btnDapAnCNghe.ForeColor = Color.Black;
            btnDapAnDNghe.ForeColor = Color.Black;



            Guna.UI2.WinForms.Guna2Button button = sender as Guna.UI2.WinForms.Guna2Button;


            button.FillColor = Color.Green;
            button.ForeColor = Color.White;

            selectedAnswerCau3 = button.Text;
        }



















        WindowsMediaPlayer player = new WindowsMediaPlayer();
        private async void btnNghe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(audioUrl))
                return;

            string tempFile = Path.Combine(
                Path.GetTempPath(),
                "audio_nghe_" + Guid.NewGuid() + ".mp3"
            );

            using (WebClient wc = new WebClient())
            {
                await wc.DownloadFileTaskAsync(new Uri(audioUrl), tempFile);
            }

            player.controls.stop();
            player.URL = tempFile;
            player.controls.play();
        }




        List<CauHoiTracNghiem> DanhSachCauHoiTracNghiem = new List<CauHoiTracNghiem>();
        List<CauHoiNghe> DanhSachCauHoiNghe = new List<CauHoiNghe>();
        string correctAnswerCau2 = "";
        string correctAnswerCau3 = "";
        private void HienThiCauHoiTracNghiem(CauHoiTracNghiem cauHoi)
        {
            lblCauHoiTracNghiem.Text = cauHoi.Question;
            btnDapAnATracNghiem.Text = cauHoi.Options[0];
            btnDapAnBTracNghiem.Text = cauHoi.Options[1];
            btnDapAnCTracNghiem.Text = cauHoi.Options[2];
            btnDapAnDTracNghiem.Text = cauHoi.Options[3];
        }
        string audioUrl = "";
        private void HienThiCauHoiNghe(CauHoiNghe cauHoi)
        {
            audioUrl = cauHoi.AudioUrl;
            btnDapAnANghe.Text = cauHoi.Options[0];
            btnDapAnBNghe.Text = cauHoi.Options[1];
            btnDapAnCNghe.Text = cauHoi.Options[2];
            btnDapAnDNghe.Text = cauHoi.Options[3];
        }
        private async void frmOnTap_Load(object sender, EventArgs e)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                long userID = Properties.Settings.Default.UserID;
                string url = $"rest/v1/lichsutratu?user_id=eq.{userID}&select=word,brief_definition_quiz";

                HttpResponseMessage response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return;

                string jsonResponse = await response.Content.ReadAsStringAsync();
                JArray data = JArray.Parse(jsonResponse);













                // ================= KIỂM TRA NẾU LÀ LÀM LẠI =================
                if (_isLamLai)
                {
                    // ================= NẾU LÀ LÀM LẠI =================
                    // Lấy dữ liệu đã lưu từ bảng ketquaontap
                    string urlSaved = $"rest/v1/ketquaontap?user_id=eq.{userID}&order=thoidiem.desc&limit=1";

                    HttpResponseMessage responseSaved = await client.GetAsync(urlSaved);
                    if (responseSaved.IsSuccessStatusCode)
                    {
                        string jsonResponseSaved = await responseSaved.Content.ReadAsStringAsync();
                        JArray savedData = JArray.Parse(jsonResponseSaved);

                        if (savedData.Count > 0)
                        {
                            var latestRecord = savedData.FirstOrDefault();

                            // HIỂN THỊ DỮ LIỆU ĐÃ LƯU
                            // Câu hỏi trắc nghiệm
                            if (latestRecord["lblCauHoiTracNghiem"] != null)
                                lblCauHoiTracNghiem.Text = latestRecord["lblCauHoiTracNghiem"].ToString();

                            if (latestRecord["btnDapAnATracNghiem"] != null)
                                btnDapAnATracNghiem.Text = latestRecord["btnDapAnATracNghiem"].ToString();

                            if (latestRecord["btnDapAnBTracNghiem"] != null)
                                btnDapAnBTracNghiem.Text = latestRecord["btnDapAnBTracNghiem"].ToString();

                            if (latestRecord["btnDapAnCTracNghiem"] != null)
                                btnDapAnCTracNghiem.Text = latestRecord["btnDapAnCTracNghiem"].ToString();

                            if (latestRecord["btnDapAnDTracNghiem"] != null)
                                btnDapAnDTracNghiem.Text = latestRecord["btnDapAnDTracNghiem"].ToString();

                            // Lưu đáp án đúng để check
                            if (latestRecord["correctAnswerCau2"] != null)
                                correctAnswerCau2 = latestRecord["correctAnswerCau2"].ToString();

                            // Câu hỏi nghe
                            if (latestRecord["btnDapAnANghe"] != null)
                                btnDapAnANghe.Text = latestRecord["btnDapAnANghe"].ToString();

                            if (latestRecord["btnDapAnBNghe"] != null)
                                btnDapAnBNghe.Text = latestRecord["btnDapAnBNghe"].ToString();

                            if (latestRecord["btnDapAnCNghe"] != null)
                                btnDapAnCNghe.Text = latestRecord["btnDapAnCNghe"].ToString();

                            if (latestRecord["btnDapAnDNghe"] != null)
                                btnDapAnDNghe.Text = latestRecord["btnDapAnDNghe"].ToString();

                            // Lưu đáp án đúng để check
                            if (latestRecord["correctAnswerCau3"] != null)
                                correctAnswerCau3 = latestRecord["correctAnswerCau3"].ToString();

                            // Lưu audio URL
                            if (latestRecord["audioUrl"] != null)
                                audioUrl = latestRecord["audioUrl"].ToString();

                            // DONE! Không cần load random nữa
                            return;
                        }
                    }
                }












                // nếu chưa làm lại, load random bình thường
                Random rd = new Random();

                foreach (var item in data)
                {
                    string word = item["word"]?.ToString() ?? "";
                    string definition = item["brief_definition_quiz"]?.ToString() ?? "";

                    if (string.IsNullOrEmpty(word) || string.IsNullOrEmpty(definition))
                        continue;

                    // ================= TẠO OPTIONS =================
                    var options = new List<string>();
                    options.Add(definition);

                    var definitionsForWrongAnswers = data
                        .Where(x => x["brief_definition_quiz"]?.ToString() != definition)
                        .Select(x => x["brief_definition_quiz"]?.ToString() ?? "")
                        .Where(def => !string.IsNullOrEmpty(def))
                        .Distinct()
                        .OrderBy(x => rd.Next())
                        .Take(3)
                        .ToList();

                    options.AddRange(definitionsForWrongAnswers);
                    options = options.OrderBy(x => rd.Next()).ToList();

                    int correctAnswerIndex = options.IndexOf(definition);

                    // ================= CÂU TRẮC NGHIỆM CHỮ =================
                    DanhSachCauHoiTracNghiem.Add(new CauHoiTracNghiem
                    {
                        Word = word,
                        Question = $"What is the definition of '{word}'?",
                        Options = options,
                        CorrectAnswer = definition,
                        CorrectAnswerIndex = correctAnswerIndex
                    });

                    // ================= CÂU NGHE =================
                    string audioUrl = await GetWordAudioAsync(word);
                    if (string.IsNullOrWhiteSpace(audioUrl))
                    {
                        audioUrl =
                            $"https://translate.google.com/translate_tts?ie=UTF-8&q={Uri.EscapeDataString(word)}&tl=en&client=tw-ob";
                    }

                    // ---- OPTIONS LÀ TIẾNG ANH ----
                    var wordOptions = new List<string>();
                    wordOptions.Add(word);

                    var wrongWords = data
                        .Where(x => x["word"]?.ToString() != word)
                        .Select(x => x["word"]?.ToString() ?? "")
                        .Where(w => !string.IsNullOrEmpty(w))
                        .Distinct()
                        .OrderBy(x => rd.Next())
                        .Take(3)
                        .ToList();

                    wordOptions.AddRange(wrongWords);
                    wordOptions = wordOptions.OrderBy(x => rd.Next()).ToList();

                    int correctWordIndex = wordOptions.IndexOf(word);

                    DanhSachCauHoiNghe.Add(new CauHoiNghe
                    {
                        Word = word,
                        Question = "Listen and choose the correct word",
                        Options = wordOptions,            // TIẾNG ANH
                        CorrectAnswer = word,              // WORD
                        CorrectAnswerIndex = correctWordIndex,
                        AudioUrl = audioUrl
                    });

                }

                // ================= HIỂN THỊ =================
                int index;

                if (DanhSachCauHoiTracNghiem.Count > 0)
                {
                    index = rd.Next(DanhSachCauHoiTracNghiem.Count);
                    HienThiCauHoiTracNghiem(DanhSachCauHoiTracNghiem[index]);
                    correctAnswerCau2 = DanhSachCauHoiTracNghiem[index].CorrectAnswer;
                }

                if (DanhSachCauHoiNghe.Count > 0)
                {
                    index = rd.Next(DanhSachCauHoiNghe.Count);
                    HienThiCauHoiNghe(DanhSachCauHoiNghe[index]);
                    correctAnswerCau3 = DanhSachCauHoiNghe[index].CorrectAnswer;
                }
            }
        }
        private async Task<string> GetWordAudioAsync(string word)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // API free của dictionaryapi.dev
                    string url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
                    HttpResponseMessage response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        return null;

                    string json = await response.Content.ReadAsStringAsync();
                    JArray data = JArray.Parse(json);

                    var phonetics = data[0]["phonetics"];
                    if (phonetics == null)
                        return null;

                    foreach (var p in phonetics)
                    {
                        string audio = p["audio"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(audio))
                        {
                            // Nếu API trả về //ssl...
                            if (audio.StartsWith("//"))
                                audio = "https:" + audio;

                            return audio;
                        }
                    }
                }
            }
            catch
            {
                // bỏ qua lỗi, fallback Google TTS
            }

            return null;
        }





















        //=============================================================================================
        //Nôp bài
        //=============================================================================================
        //
        private bool KhoaClick = false;

        //số lượng câu đúng
        bool[] isCorrect = new bool[3];
        int isCorrectCount = 0;
        int isWrongCount = 0;
        private void btnDongY_Click(object sender, EventArgs e)
        {
            btnNopBai.Visible = false;
            btnTiepTuc.Visible = true;
            pnlNopBai.Visible = false;

            CheckCau1();
            CheckCau2();
            CheckCau3();


            // khóa không cho click các đáp án nữa
            KhoaClick = true;


            //Hiển thị đáp án sai câu 2
            if (selectedAnswerCau2 != correctAnswerCau2)
            {
                if (btnDapAnATracNghiem.Text == selectedAnswerCau2)
                {
                    btnDapAnATracNghiem.FillColor = Color.Red;
                    btnDapAnATracNghiem.ForeColor = Color.White;
                }
                else if (btnDapAnBTracNghiem.Text == selectedAnswerCau2)
                {
                    btnDapAnBTracNghiem.FillColor = Color.Red;
                    btnDapAnBTracNghiem.ForeColor = Color.White;
                }
                else if (btnDapAnCTracNghiem.Text == selectedAnswerCau2)
                {
                    btnDapAnCTracNghiem.FillColor = Color.Red;
                    btnDapAnCTracNghiem.ForeColor = Color.White;
                }
                else if (btnDapAnDTracNghiem.Text == selectedAnswerCau2)
                {
                    btnDapAnDTracNghiem.FillColor = Color.Red;
                    btnDapAnDTracNghiem.ForeColor = Color.White;
                }
            }
            // Hiển thị đáp án đúng câu 2
            if (btnDapAnATracNghiem.Text == correctAnswerCau2)
            {
                btnDapAnATracNghiem.FillColor = Color.Green;
                btnDapAnATracNghiem.ForeColor = Color.White;
            }
            else if (btnDapAnBTracNghiem.Text == correctAnswerCau2)
            {
                btnDapAnBTracNghiem.FillColor = Color.Green;
                btnDapAnBTracNghiem.ForeColor = Color.White;
            }
            else if (btnDapAnCTracNghiem.Text == correctAnswerCau2)
            {
                btnDapAnCTracNghiem.FillColor = Color.Green;
                btnDapAnCTracNghiem.ForeColor = Color.White;
            }
            else if (btnDapAnDTracNghiem.Text == correctAnswerCau2)
            {
                btnDapAnDTracNghiem.FillColor = Color.Green;
                btnDapAnDTracNghiem.ForeColor = Color.White;
            }
            //Hiển thị đáp án sai câu 3
            if (selectedAnswerCau3 != correctAnswerCau3)
            {
                if (btnDapAnANghe.Text == selectedAnswerCau3)
                {
                    btnDapAnANghe.FillColor = Color.Red;
                    btnDapAnANghe.ForeColor = Color.White;
                }
                else if (btnDapAnBNghe.Text == selectedAnswerCau3)
                {
                    btnDapAnBNghe.FillColor = Color.Red;
                    btnDapAnBNghe.ForeColor = Color.White;
                }
                else if (btnDapAnCNghe.Text == selectedAnswerCau3)
                {
                    btnDapAnCNghe.FillColor = Color.Red;
                    btnDapAnCNghe.ForeColor = Color.White;
                }
                else if (btnDapAnDNghe.Text == selectedAnswerCau3)
                {
                    btnDapAnDNghe.FillColor = Color.Red;
                    btnDapAnDNghe.ForeColor = Color.White;
                }
            }
            // Hiển thị đáp án đúng câu 3
            if (btnDapAnANghe.Text == correctAnswerCau3)
            {
                btnDapAnANghe.FillColor = Color.Green;
                btnDapAnANghe.ForeColor = Color.White;
            }
            else if (btnDapAnBNghe.Text == correctAnswerCau3)
            {
                btnDapAnBNghe.FillColor = Color.Green;
                btnDapAnBNghe.ForeColor = Color.White;
            }
            else if (btnDapAnCNghe.Text == correctAnswerCau3)
            {
                btnDapAnCNghe.FillColor = Color.Green;
                btnDapAnCNghe.ForeColor = Color.White;
            }
            else if (btnDapAnDNghe.Text == correctAnswerCau3)
            {
                btnDapAnDNghe.FillColor = Color.Green;
                btnDapAnDNghe.ForeColor = Color.White;
            }
        }
        private void btnNopBai_Click(object sender, EventArgs e)
        {
            pnlNopBai.Visible = true;
            pnlNopBai.BringToFront();

        }
        private async void btnTiepTuc_Click(object sender, EventArgs e)
        {
            // Hiển thị panel kết quả
            pnlHienKetQua.Visible = true;
            pnlHienKetQua.BringToFront();



            // Hiển thị kết quả
            isCorrectCount = isCorrect.Count(c => c);
            isWrongCount = isCorrect.Length - isCorrectCount;

            await SaveKetQuaOnTap(isCorrectCount, isWrongCount);



            lblSoCauDung.Text = $"Số câu đúng: {isCorrectCount}";
            lblSoCauSai.Text = $"Số câu sai: {isWrongCount}";
            lblSoCauDungTron.Text = $"Số câu đúng: {isCorrectCount}";
            lblSoCauSaiTron.Text = $"Số câu sai: {isWrongCount}";
        }
        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            pnlNopBai.Visible = false;


        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            // Quay lại form frmMoOnTap
            this.Parent.Visible = false;
        }







        // Hiển thị kết quả ôn tập bằng bảng
        private void pnlHienKetQua_VisibleChanged(object sender, EventArgs e)
        {
            // Khởi động hiệu ứng bảng thông số cột
            progressDung = 0;
            progressSai = 0;
            BangThongSoDungTimer.Start();
            BangThongSoSaiTimer.Start();

            // Khởi động hiệu ứng biểu đồ tròn
            sweepAngleDung = 0;
            sweepAngleSai = 0;
            SweepTimer.Start();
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
            int heightDung = (int)((isCorrectCount / (float)(isCorrectCount + isWrongCount)) * pnlBieuDoDung.Height);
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
            int heightSai = (int)((isWrongCount / (float)(isCorrectCount + isWrongCount)) * pnlBieuDoDung.Height);
            if (progressSai >= heightSai)
            {
                progressSai = heightSai;
                BangThongSoSaiTimer.Stop();
            }
            // Vẽ cột sai
            e.Graphics.FillRectangle(Brushes.Red, 0, pnlBieuDoSai.Height - progressSai, pnlBieuDoSai.Width, progressSai);
        }

        private void BangThongSoDungTimerNopBai_Tick(object sender, EventArgs e)
        {
            pnlBieuDoDung.Invalidate();
        }

        private void BangThongSoSaiTimerNopBai_Tick(object sender, EventArgs e)
        {
            pnlBieuDoSai.Invalidate();
        }









        //====================================================================================
        // Xử lý bảng biểu đồ tròn
        //====================================================================================
        int sweepAngleDung = 0;
        int sweepAngleSai = 0;
        private void pnlBieuDoTron_Paint(object sender, PaintEventArgs e)
        {
            if (isCorrectCount + isWrongCount == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int total = isCorrectCount + isWrongCount;

            float angleDung = isCorrectCount * 360f / total;
            float angleSai = isWrongCount * 360f / total;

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

        private void SweepTimerNopBai_Tick(object sender, EventArgs e)
        {
            if (isCorrectCount + isWrongCount == 0) return;

            float angleDungMax = isCorrectCount * 360f / (isCorrectCount + isWrongCount);
            float angleSaiMax = isWrongCount * 360f / (isCorrectCount + isWrongCount);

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

            pnlBieuDoTron.Invalidate();
        }










        // Lưu kết quả ôn tập lên Supabase
        private async Task SaveKetQuaOnTap(int soDung, int soSai)
        {
            string baseUrl = "https://oojoygjadyeiqkmfmpfu.supabase.co/";
            string apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im9vam95Z2phZHllaXFrbWZtcGZ1Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjI5Mjk4ODYsImV4cCI6MjA3ODUwNTg4Nn0.3qDs85ilnSukIrvIpce-jmMSgcxTY9OMrX78hEk1Ve0";

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Add("apikey", apiKey);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                long userID = Properties.Settings.Default.UserID;

                var body = new
                {
                    user_id = userID,
                    soluongdung = soDung,
                    soluongsai = soSai,
                    thoidiem = DateTime.UtcNow,
                    correctAnswerCau2 = correctAnswerCau2,
                    correctAnswerCau3 = correctAnswerCau3,
                    lblCauHoiTracNghiem = lblCauHoiTracNghiem.Text,
                    btnDapAnATracNghiem = btnDapAnATracNghiem.Text,
                    btnDapAnBTracNghiem = btnDapAnBTracNghiem.Text,
                    btnDapAnCTracNghiem = btnDapAnCTracNghiem.Text,
                    btnDapAnDTracNghiem = btnDapAnDTracNghiem.Text,
                    audioUrl = audioUrl,
                    btnDapAnANghe = btnDapAnANghe.Text,
                    btnDapAnBNghe = btnDapAnBNghe.Text,
                    btnDapAnCNghe = btnDapAnCNghe.Text,
                    btnDapAnDNghe = btnDapAnDNghe.Text

                };

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                HttpContent content =
                    new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response =
                    await client.PostAsync("rest/v1/ketquaontap", content);
            }
        }









        // Kiểm tra câu 1
        string Answer = "CAT";
        Rectangle? highlightRect = null;

        private void CheckCau1()
        {
            // ================= NGANG =================
            for (int row = 0; row < rows; row++)
            {
                int posInAnswer = 0;
                int startCol = -1;
                int DoDaiAnswer = 0;

                for (int col = 0; col < cols; col++)
                {
                    int index = row * cols + col;
                    string cell = WordOccupied[index];





                    if (cell != null || Occupied[index] == false)
                    {
                        if (Occupied[index] == false)
                        {
                            if (posInAnswer > 0 && posInAnswer < Answer.Length)
                                DoDaiAnswer++;
                            continue;
                        }




                        if (cell != Answer[posInAnswer].ToString())
                        {
                            posInAnswer = 0;
                            DoDaiAnswer = 0;
                            startCol = -1;
                            continue;
                        }

                        if (cell == Answer[posInAnswer].ToString())
                        {
                            if (posInAnswer == 0)
                                startCol = col;

                            posInAnswer++;
                            DoDaiAnswer++;

                            if (posInAnswer == Answer.Length)
                            {
                                // lưu hình chữ nhật
                                highlightRect = new Rectangle(
                                    startCol * cellSize,
                                    row * cellSize,
                                    DoDaiAnswer * cellSize,
                                    cellSize
                                );

                                isCorrect[0] = true;
                                pnlGrid.Invalidate();
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (posInAnswer > 0 && posInAnswer < Answer.Length)
                            DoDaiAnswer++;
                    }


                }
            }

            // ================= DỌC =================
            for (int col = 0; col < cols; col++)
            {
                int posInAnswer = 0;
                int startRow = -1;
                int DoDaiAnswer = 0;

                for (int row = 0; row < rows; row++)
                {
                    int index = row * cols + col;
                    string cell = WordOccupied[index];

                    if (cell != null || Occupied[index] == false)
                    {
                        if (Occupied[index] == false)
                        {
                            if (posInAnswer > 0 && posInAnswer < Answer.Length)
                                DoDaiAnswer++;
                            continue;
                        }



                        if (cell != Answer[posInAnswer].ToString())
                        {
                            posInAnswer = 0;
                            DoDaiAnswer = 0;
                            startRow = -1;
                            continue;
                        }

                        if (cell == Answer[posInAnswer].ToString())
                        {
                            if (posInAnswer == 0)
                                startRow = row;

                            posInAnswer++;
                            DoDaiAnswer++;


                            if (posInAnswer == Answer.Length)
                            {

                                highlightRect = new Rectangle(
                                    col * cellSize,
                                    startRow * cellSize,
                                    cellSize,
                                    DoDaiAnswer * cellSize
                                );

                                isCorrect[0] = true;
                                pnlGrid.Invalidate();
                                return;
                            }
                        }
                    }
                    else
                    {
                        if (posInAnswer > 0 && posInAnswer < Answer.Length)
                            DoDaiAnswer++;
                    }

                }

                //không tìm thấy
                highlightRect = null;
                isCorrect[0] = false;
                pnlGrid.Invalidate();
            }
        }

        // Kiểm tra câu 2
        private void CheckCau2()
        {
            if (selectedAnswerCau2 == "")
            {
                return;
            }

            //kiểm tra đáp án trắc nghiệm
            if (correctAnswerCau2.CompareTo(selectedAnswerCau2) == 0)
            {
                isCorrect[1] = true;
            }
            else
            {
                isCorrect[1] = false;
            }
        }
        // Kiểm tra câu 3
        private void CheckCau3()
        {
            if (selectedAnswerCau3 == "")
            {
                return;
            }
            //kiểm tra đáp án trắc nghiệm
            if (correctAnswerCau3.CompareTo(selectedAnswerCau3) == 0)
            {
                isCorrect[2] = true;
            }
            else
            {
                isCorrect[2] = false;
            }


        }


    }
}