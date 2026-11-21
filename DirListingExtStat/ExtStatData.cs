using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirListingExtStat
{
    class ExtStatData
    {
        private string[] headings;
        private string[,] data;
        private bool[] rightAlign;
        private string[] footer;

        public ExtStatData(string[] headings, string[,] data, bool[] rightAlign, string[] footer = null)
        {
            if (headings.Length != data.GetLength(1) || headings.Length != rightAlign.Length || (footer != null && headings.Length != footer.Length))
            {
                throw new ArgumentException();
            }

            this.headings = headings;
            this.data = data;
            this.rightAlign = rightAlign;
            this.footer = footer;
        }

        public string[] Headings { get => headings; }
        public string[,] Data { get => data; }
        public bool[] RightAlign { get => rightAlign; }
        public string[] Footer { get => footer; }
        public int Columns { get => headings.Length; }
        public int TotalRows { get => 1 + DataRows + (HasFooter ? 1 : 0); }
        public int DataRows { get => data.GetLength(0); }
        public bool HasFooter { get => footer != null;  }
    }
}
