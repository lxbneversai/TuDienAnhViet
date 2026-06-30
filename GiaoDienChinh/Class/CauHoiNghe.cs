using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GiaoDienChinh;

namespace GiaoDienChinh
{
    internal class CauHoiNghe
    {
        public string Word { get; set; }
        public string Question { get; set; }
        public List<string> Options { get; set; }

        public string CorrectAnswer { get; set; }
        public int CorrectAnswerIndex { get; set; }

        public string AudioUrl { get; set; }
    }

}
