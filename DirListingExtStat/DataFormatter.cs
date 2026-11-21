using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirListingExtStat
{
    class DataFormatter
    {
        private string numberFormat;
        private DataSizeUnit sizeUnit;
        private bool percentInCSV;
        private ColumOrder columOrder;
        private int showTopExts;
        private List<FileType> topExts = new List<FileType>();
        private bool showExtCountForTypes;

        public string NumberFormat { get => numberFormat; set => numberFormat = value; }
        internal DataSizeUnit SizeUnit { get => sizeUnit; set => sizeUnit = value; }
        public bool PercentInCSV { get => percentInCSV; set => percentInCSV = value; }
        internal ColumOrder ColumOrder { get => columOrder; set => columOrder = value; }
        public int ShowTopExts { get => showTopExts; set => showTopExts = value; }
        internal List<FileType> TopExts { get => topExts; set => topExts = value; }
        public bool ShowExtsCountForTypes { get => showExtCountForTypes; set => showExtCountForTypes = value; }

        public DataFormatter(string numberFormat, DataSizeUnit sizeUnit, bool percentInCSV, ColumOrder columOrder, int showTopExts, bool showExtsCountForTypes)
        {
            this.numberFormat = numberFormat;
            this.sizeUnit = sizeUnit;
            this.percentInCSV = percentInCSV;
            this.columOrder = columOrder;
            this.showTopExts = showTopExts;
            this.showExtCountForTypes = showExtsCountForTypes;
        }

        public string[] MakeExtStatTable(List<FileType> extStats, bool totals, int maxExtLength, int maxItems = int.MaxValue, bool showTypes = false)
        {
            ExtStatData extStatData = MakeExtStatData(extStats, totals, maxExtLength, maxItems, showTypes);
            return MakeTable(extStatData.Headings, extStatData.Data, extStatData.RightAlign, true, extStatData.Footer);
        }

        public ExtStatData MakeExtStatData(List<FileType> extStats, bool totals, int maxExtLength, int maxItems = int.MaxValue, bool showTypes = false, bool csv = false)
        {
            int showTopExts = showTypes ? this.showTopExts : 0;
            bool showExtCountForTypes = this.showExtCountForTypes && showTypes;

            string percentFormat = percentInCSV || !csv ? "P2" : "F4";

            int bytesCol = columOrder == ColumOrder.SizeFirst ? 1 : 3;
            int filesCol = columOrder == ColumOrder.FilesFirst ? 1 : 3;
            int averageCol = 5;
            int extCountCol = showTopExts + 1;

            bytesCol += showTopExts + (showExtCountForTypes ? 1 : 0);
            filesCol += showTopExts + (showExtCountForTypes ? 1 : 0);
            averageCol += showTopExts + (showExtCountForTypes ? 1 : 0);

            // Set heading names
            string[] headings = new string[6 + showTopExts + (showExtCountForTypes ? 1 : 0)];
            bool[] rightAlign = new bool[6 + showTopExts + (showExtCountForTypes ? 1 : 0)];
            headings[0] = showTypes ? "Type" : "Ext";
            rightAlign[0] = false;
            for (int i = 0; i < showTopExts; i++)
            {
                headings[i + 1] = Ordinal(i + 1);
                rightAlign[i + 1] = false;
            }
            if (showExtCountForTypes)
            {
                headings[extCountCol] = "Exts";
                rightAlign[extCountCol] = true;
            }
            headings[filesCol] = "Files";
            rightAlign[filesCol] = true;
            headings[filesCol + 1] = percentInCSV || !csv ? "% files" : "Portion of total files";
            rightAlign[filesCol + 1] = true;
            headings[bytesCol] = sizeUnit == DataSizeUnit.Bytes ? "Size (bytes)" : "Size";
            rightAlign[bytesCol] = true;
            headings[bytesCol + 1] = percentInCSV || !csv ? 
                (sizeUnit == DataSizeUnit.Bytes ? "% bytes" : "% size") :
                (sizeUnit == DataSizeUnit.Bytes ? "Portion of total bytes" : "Portion of total size");
            rightAlign[bytesCol + 1] = true;
            headings[averageCol] = sizeUnit == DataSizeUnit.Bytes ? "Bytes per file" : "Average";
            rightAlign[averageCol] = true;


            // Calculate totals
            long totalFiles = 0;
            long totalBytes = 0;
            for (int i = 0; i < extStats.Count; i++)
            {
                totalFiles += extStats[i].Files;
                totalBytes += extStats[i].Bytes;
            }

            // Format data
            int dataRows = Math.Min(extStats.Count, maxItems);
            bool showOther = maxItems < extStats.Count;
            int extraRows = showOther ? 1 : 0;
            string[,] data = new string[dataRows + extraRows, headings.Length];
            for (int i = 0; i < dataRows; i++)
            {
                if (extStats[i].Extention.Length <= maxExtLength)
                {
                    data[i, 0] = extStats[i].Extention == "" && csv ? "<no ext>" : extStats[i].Extention;
                }
                else
                {
                    data[i, 0] = extStats[i].Extention.Substring(0, maxExtLength - 2) + "..";
                }
                for (int j = 0; j < showTopExts; j++)
                {
                    data[i, j + 1] = extStats[i].TopExts.Count > j ? extStats[i].TopExts[j].Extention : "";
                }
                if (showExtCountForTypes)
                {
                    data[i, extCountCol] = extStats[i].TopExts.Count.ToString(numberFormat);
                }
                data[i, filesCol] = extStats[i].Files.ToString(numberFormat);
                data[i, filesCol + 1] = ((double)extStats[i].Files / totalFiles).ToString(percentFormat).Replace(" ", "");
                data[i, bytesCol] = FormatDataSize(extStats[i].Bytes, numberFormat);
                data[i, bytesCol + 1] = ((double)extStats[i].Bytes / totalBytes).ToString(percentFormat).Replace(" ", "");
                data[i, averageCol] = FormatDataSize(extStats[i].BytesPerFile, numberFormat);
            }

            // Add "Other" row if there's other extensions that are not shown
            if (showOther)
            {
                long otherFiles = 0;
                long otherBytes = 0;
                for (int i = dataRows; i < extStats.Count; i++)
                {
                    otherFiles += extStats[i].Files;
                    otherBytes += extStats[i].Bytes;
                }
                data[data.GetLength(0) - 1, 0] = "Other";
                data[data.GetLength(0) - 1, filesCol] = otherFiles.ToString(numberFormat);
                data[data.GetLength(0) - 1, filesCol + 1] = ((double)otherFiles / totalFiles).ToString(percentFormat).Replace(" ", "");
                data[data.GetLength(0) - 1, bytesCol] = FormatDataSize(otherBytes, numberFormat);
                data[data.GetLength(0) - 1, bytesCol + 1] = ((double)otherBytes / totalBytes).ToString(percentFormat).Replace(" ", "");
                data[data.GetLength(0) - 1, averageCol] = FormatDataSize(otherBytes / otherFiles, numberFormat);
            }

            // Add totals row
            if (totals && extStats.Count != 1)
            {
                string[] footer = new string[headings.Length];
                footer[0] = "Total";
                for (int i = 0; i < showTopExts; i++)
                {
                    footer[i + 1] = topExts.Count > i ? topExts[i].Extention : "";
                }
                if (showExtCountForTypes)
                {
                    footer[extCountCol] = TopExts.Count.ToString(numberFormat);
                }
                footer[filesCol] = totalFiles.ToString(numberFormat);
                footer[filesCol + 1] = "";
                footer[bytesCol] = FormatDataSize(totalBytes, numberFormat);
                footer[bytesCol + 1] = "";
                try
                {
                    footer[averageCol] = FormatDataSize(totalBytes / totalFiles, numberFormat);
                }
                catch (DivideByZeroException)
                {
                    footer[averageCol] = "N/A";
                }
                return new ExtStatData(headings, data, rightAlign, footer);
            }

            // Make table
            return new ExtStatData(headings, data, rightAlign);
        }

        public string[] MakeExtStatCSV(List<FileType> extStats, bool totals, int maxItems = int.MaxValue, bool showTypes = false)
        {
            string[,] extStatData = MakeExtStatDataCSV(extStats, totals, maxItems, showTypes);
            return MakeCSV(extStatData);
        }

        public string[,] MakeExtStatDataCSV(List<FileType> extStats, bool totals, int maxItems = int.MaxValue, bool showTypes = false)
        {
            ExtStatData data = MakeExtStatData(extStats, totals, int.MaxValue, maxItems, showTypes, true);

            string[,] csvData = new string[data.TotalRows, data.Columns];

            for (int i = 0; i < data.Columns; i++)
            {
                csvData[0, i] = data.Headings[i];
            }

            for (int i = 0; i < data.DataRows; i++)
            {
                for (int j = 0; j < data.Columns; j++)
                {
                    csvData[i + 1, j] = data.Data[i, j];
                }
            }

            if (data.HasFooter)
            {
                for (int i = 0; i < data.Columns; i++)
                {
                    csvData[data.TotalRows - 1, i] = data.Footer[i];
                }
            }

            return csvData;

        }

        private string[] MakeTable(string[] headings, string[,] data, bool[] rightAlign, bool topBottomBorders, string[] footer = null)
        {
            // Throw an exeption if the heading, data, and right align have different numbers of colums
            if ((headings.Length != data.GetLength(1)) || (headings.Length != rightAlign.Length) || (footer != null && headings.Length != footer.Length))
            {
                throw new ArgumentException();
            }

            List<string> table = new List<string>();

            // Calculate column widths
            int[] columnWidths = new int[headings.Length];
            for (int i = 0; i < headings.Length; i++)
            {
                columnWidths[i] = headings[i].Length;
            }
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    if (columnWidths[j] < data[i, j].Length)
                    {
                        columnWidths[j] = data[i, j].Length;
                    }
                }
            }
            if (footer != null)
            {
                for (int i = 0; i < footer.Length; i++)
                {
                    if (columnWidths[i] < footer[i].Length)
                    {
                        columnWidths[i] = footer[i].Length;
                    }
                }
            }

            // Row border text
            string rowBorder = "+";
            for (int i = 0; i < columnWidths.Length; i++)
            {
                rowBorder += "".PadRight(columnWidths[i] + 2, '-') + "+";
            }

            // Top border
            if (topBottomBorders)
            {
                table.Add(rowBorder);
            }

            // Header
            string header = "|";
            for (int i = 0; i < headings.Length; i++)
            {
                if (rightAlign[i])
                {
                    header += " " + headings[i].PadLeft(columnWidths[i]) + " |";
                }
                else
                {
                    header += " " + headings[i].PadRight(columnWidths[i]) + " |";
                }
            }
            table.Add(header);
            table.Add(rowBorder);

            // Data
            for (int i = 0; i < data.GetLength(0); i++)
            {
                string row = "|";
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    if (rightAlign[j])
                    {
                        row += " " + data[i, j].PadLeft(columnWidths[j]) + " |";
                    }
                    else
                    {
                        row += " " + data[i, j].PadRight(columnWidths[j]) + " |";
                    }
                }
                table.Add(row);
            }

            // Footer
            if (footer != null)
            {
                table.Add(rowBorder);
                string footerString = "|";
                for (int i = 0; i < footer.Length; i++)
                {
                    if (rightAlign[i])
                    {
                        footerString += " " + footer[i].PadLeft(columnWidths[i]) + " |";
                    }
                    else
                    {
                        footerString += " " + footer[i].PadRight(columnWidths[i]) + " |";
                    }
                }
                table.Add(footerString);
            }

            // Bottom border
            if (topBottomBorders)
            {
                table.Add(rowBorder);
            }

            return table.ToArray();
        }

        private string[] MakeCSV(string[,] data)
        {
            string[] csv = new string[data.GetLength(0)];
            for (int i = 0; i < data.GetLength(0); i++)
            {
                StringBuilder row = new StringBuilder();
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    string cell = data[i, j];
                    if (cell.Contains(','))
                    {
                        cell = "\"" + cell + "\"";
                    }
                    row.Append(cell + (j < data.GetLength(1) - 1 ? "," : ""));
                }
                csv[i] = row.ToString();
            }
            return csv;
        }

        private string FormatDataSize(long bytes)
        {
            return FormatDataSize(bytes, numberFormat);
        }

        private string FormatDataSize(long bytes, string numberFormat)
        {
            if (sizeUnit == DataSizeUnit.Bytes)
            {
                return bytes.ToString(numberFormat);
            }

            string[] prefixes = { "", "K", "M", "G", "T", "P", "E" };

            int unitsPerMagnitude = sizeUnit == DataSizeUnit.Binary ? 1024 : 1000;

            long magnitude = 1;
            string unitPrefix = "";
            foreach (string prefix in prefixes)
            {
                if (bytes < magnitude * unitsPerMagnitude)
                {
                    unitPrefix = prefix;
                    break;
                }
                magnitude *= unitsPerMagnitude;
            }

            if (sizeUnit == DataSizeUnit.Decimal && unitPrefix == "K")
            {
                unitPrefix = unitPrefix.ToLower();
            }

            if (sizeUnit == DataSizeUnit.Binary && unitPrefix != "")
            {
                unitPrefix += "i";
            }

            string unit = unitPrefix + "B";

            double value = (double)bytes / magnitude;

            string valueFormat;
            if (unitPrefix == "")
            {
                valueFormat = "0";
            }
            else
            {
                if (value < 10)
                {
                    valueFormat = "0.00";
                }
                else if (value < 100)
                {
                    valueFormat = "0.0";
                }
                else
                {
                    valueFormat = "0";
                }
            }

            return value.ToString(valueFormat) + " " + unit;
        }

        private static string Ordinal(int number)
        {
            string ordinal = "th";
            if (number - (number % 10) != 10)
            {
                switch (number % 10)
                {
                    case 1: ordinal = "st"; break;
                    case 2: ordinal = "nd"; break;
                    case 3: ordinal = "rd"; break;
                }
            }
            return number + ordinal;
        }
    }
}
