using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirListingExtStat
{
    class ExtType
    {
        private string type;
        private string[] extentions;

        public ExtType(string type, string[] extentions)
        {
            this.type = type;
            this.extentions = extentions;
        }

        public string Type { get => type; }
        public string[] Extentions { get => extentions; }
    }
}
