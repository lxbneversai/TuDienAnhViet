using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiaoDienChinh
{
    internal class ShapeBlock
    {




        public string Name { get; private set; }            // Tên hình
        public List<Point> Cells { get; private set; }      // Danh sách các ô cấu thành hình
        public Color Color { get; set; }                    // Màu sắc của hình
        public Point LastPosition { get; set; }             // Vị trí cuối cùng của hình khi kéo thả          ===>      //dùng để render hình
        public Point OriginalPosition { get; set; }         // Vị trí ban đầu của hình khi bắt đầu            ===>      //dùng để reset vị trí nếu thả không đúng chỗ
        public int Rotation = 0;                            // 0: không xoay, 1: xoay 90 độ, 2: xoay 180 độ, 3: xoay 270 độ
        public List<Point> WordCells { get; set; }          // Danh sách các ô có từ
        public List<String> Words { get; set; }             // Danh sách các từ trong hình

        public ShapeBlock(string name, List<Point> cells, Color color, Point lastPosition, Point originalPosition, int rotation, List<Point> wordCells, List<string> words)   // Constructor
        {
            Name = name;
            Cells = cells;
            Color = color;
            LastPosition = lastPosition;
            OriginalPosition = originalPosition;
            Rotation = rotation;
            WordCells = wordCells;
            Words = words;
        }





        public List<Point> GetRotatedCells()
        {
            List<Point> rotatedCells = new List<Point>();
            foreach (var cell in Cells)
            {
                switch(Rotation)
                {
                    case 0: // Không xoay
                        rotatedCells.Add(new Point(cell.X, cell.Y));
                        break;
                    case 1: // Xoay 90 độ
                        rotatedCells.Add(new Point(-cell.Y, cell.X));
                        break;
                    case 2: // Xoay 180 độ
                        rotatedCells.Add(new Point(-cell.X, -cell.Y));
                        break;
                    case 3: // Xoay 270 độ
                        rotatedCells.Add(new Point(cell.Y, -cell.X));
                        break;
                }
            }
            return rotatedCells;
        }
        public List<Point> GetRotatedWordCells()
        {
            List<Point> rotatedWordCells = new List<Point>();
            foreach (var wordcell in WordCells)
            {
                switch (Rotation)
                {
                    case 0:
                        rotatedWordCells.Add(new Point(wordcell.X, wordcell.Y));
                        break;
                    case 1:
                        rotatedWordCells.Add(new Point(-wordcell.Y, wordcell.X));
                        break;
                    case 2:
                        rotatedWordCells.Add(new Point(-wordcell.X, -wordcell.Y));
                        break;
                    case 3:
                        rotatedWordCells.Add(new Point(wordcell.Y, -wordcell.X));
                        break;
                }
            }
            return rotatedWordCells;
        }




    }
}
