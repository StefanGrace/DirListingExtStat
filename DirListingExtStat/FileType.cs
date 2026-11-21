using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirListingExtStat
{
    class FileType
    {
        private string extention;
        private long files;
        private long bytes;
        private List<FileType> topExts;

        public FileType(string extention, long files, long bytes)
        {
            this.extention = extention;
            this.files = files;
            this.bytes = bytes;
            topExts = new List<FileType>();
        }

        public FileType(string extention, long files, long bytes, List<FileType> topExts)
        {
            this.extention = extention;
            this.files = files;
            this.bytes = bytes;
            this.topExts = topExts;
        }

        public string Extention { get => extention; set => extention = value; }
        public long Files { get => files; set => files = value; }
        public long Bytes { get => bytes; set => bytes = value; }
        public long BytesPerFile { get => bytes / files; }
        public List<FileType> TopExts { get => topExts; set => topExts = value; }
    }
}
