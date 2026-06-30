using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using GiaoDienChinh;
using Newtonsoft.Json.Linq;

namespace GiaoDienChinh
{
    internal class CauHoiTracNghiem
    {
        // ===== CHUNG =====
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }

        // ===== DÙNG CHO CÂU NGHE =====
        public string Word { get; set; }        // từ tiếng Anh
        public string AudioUrl { get; set; }    // link audio
    }

}