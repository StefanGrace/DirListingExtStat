using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DirListingExtStat
{
    class UserInterface
    {
        private string filepath;
        private int maxRows = 20;
        private bool caseSensitive = false;
        private bool dispLowercase = false;
        private bool showTotals = true;
        private int maxExtLength = 10;
        private string numberFormat = "###,###,###,###,##0";
        private string sortBy = "bytes";
        private string find = "*";
        private int bytesInKB = 1000;
        private List<FileType> extStats = null;
        private List<FileType> sortedExtStats;

        public UserInterface(string[] args)
        {
            if (args.Length > 0)
            {
                filepath = args[0];
                ReadData();
                DisplayTable();
            }
            else
            {
                PromptInputPath();
                if (extStats == null)
                {
                    return;
                }
            }

            UserInput();
        }

        private void UserInput()
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write("Enter command: ");
                string userInput = Console.ReadLine().ToLower();

                switch (userInput)
                {
                    case "":
                        DisplayTable();
                        break;

                    case "help":
                    case "h":
                    case "?":
                        DisplayHelp();
                        break;

                    case "order":
                    case "o":
                        sortBy = "order";
                        SortExt();
                        break;

                    case "extension":
                    case "ext":
                    case "e":
                        sortBy = "ext";
                        SortExt();
                        break;

                    case "files":
                    case "f":
                        sortBy = "files";
                        SortExt();
                        break;

                    case "size":
                    case "bytes":
                    case "b":
                        sortBy = "bytes";
                        SortExt();
                        break;

                    case "average":
                    case "ave":
                    case "a":
                        sortBy = "bytes per file";
                        SortExt();
                        break;

                    case "total":
                    case "t":
                        showTotals = !showTotals;
                        break;

                    case "case":
                    case "c":
                        caseSensitive = !caseSensitive;
                        ReadData();
                        break;

                    case "disp":
                    case "d":
                        if (caseSensitive)
                        {
                            Console.WriteLine("Display case not applicable when case sensitivity is turned on.");
                        }
                        else
                        {
                            dispLowercase = !dispLowercase;
                            ApplyDispCase();
                            SortExt();
                        }
                        break;

                    case "limit":
                    case "l":
                        while (true)
                        {
                            Console.Write("Enter limit for maximum extention length (0 = all): ");
                            string userInputValue = Console.ReadLine();
                            if (userInputValue == "")
                            {
                                break;
                            }
                            try
                            {
                                int userInputInt = int.Parse(userInputValue);
                                if (userInputInt == 0)
                                {
                                    maxExtLength = int.MaxValue;
                                    break;
                                }
                                else if (userInputInt < 3)
                                {
                                    throw new ArgumentOutOfRangeException();
                                }
                                maxExtLength = userInputInt;
                                break;
                            }
                            catch
                            {
                                Console.WriteLine("Invalid value. Must be an integer 3 or larger.");
                                Console.WriteLine();
                            }
                        }
                        break;

                    case "find":
                    case "q":
                        Console.Write("Enter file extention (* for all): ");
                        string userInputExt = Console.ReadLine();
                        if (userInputExt == "*")
                        {
                            find = "*";
                            SortExt();
                            break;
                        }
                        if (!caseSensitive)
                        {
                            userInputExt = userInputExt.ToUpper();
                        }
                        FileType foundExt = null;
                        foreach (FileType ext in sortedExtStats)
                        {
                            if (ext.Extention == userInputExt)
                            {
                                foundExt = ext;
                                break;
                            }
                        }
                        if (foundExt == null)
                        {
                            Console.WriteLine("Cannot find \"" + userInputExt + "\"");
                        }
                        else
                        {
                            sortedExtStats.Remove(foundExt);
                            sortedExtStats.Insert(0, foundExt);
                            find = userInputExt;
                            DisplayTable();
                        }
                        break;

                    case "input":
                    case "i":
                        PromptInputPath();
                        break;

                    case "unit":
                    case "u":
                        if (bytesInKB == 1000)
                        {
                            bytesInKB = 1024;
                            Console.WriteLine("TXT input file size unit set to binary.");
                        }
                        else
                        {
                            bytesInKB = 1000;
                            Console.WriteLine("TXT input file size unit set to decimal.");
                        }
                        Console.WriteLine();
                        ReadData();
                        break;

                    case "save":
                    case "s":
                        SaveTable();
                        break;

                    case "csv":
                    case "v":
                        SaveCSV();
                        break;

                    case "exit":
                    case "x":
                        return;

                    default:
                        try
                        {
                            maxRows = int.Parse(userInput);
                            if (maxRows == 0)
                            {
                                maxRows = int.MaxValue;
                            }
                            else if (maxRows < 0)
                            {
                                throw new ArgumentOutOfRangeException();
                            }
                        }
                        catch
                        {
                            Console.WriteLine("Invalid command. Type \"help\" for a list of commands.");
                        }
                        break;
                }
            }
        }

        private void ReadData()
        {  
            string[] dirListings = null;
            try
            {
                dirListings = File.ReadAllLines(filepath);
            }
            catch
            {
                Console.WriteLine("Can not find \"" + filepath + "\"");
                PromptInputPath();
                return;
            }
            Console.WriteLine("Reading data...");
            try
            {
                extStats = DirListingReader.GetExtStats(dirListings, caseSensitive, bytesInKB);
                if (!caseSensitive && dispLowercase)
                {
                    ApplyDispCase();
                }
                SortExt();
            }
            catch
            {
                Console.WriteLine("TXT data is not formatted correctly.");
                PromptInputPath();
                return;
            }
        }

        private void SortExt()
        {
            switch (sortBy)
            {
                case "order":
                    sortedExtStats = extStats;
                    break;

                case "ext":
                    sortedExtStats = extStats.OrderBy(ext => ext.Extention).ToList();
                    break;

                case "files":
                    sortedExtStats = extStats.OrderByDescending(ext => ext.Files).ToList();
                    break;

                case "bytes":
                    sortedExtStats = extStats.OrderByDescending(ext => ext.Bytes).ToList();
                    break;

                case "bytes per file":
                    sortedExtStats = extStats.OrderByDescending(ext => ext.BytesPerFile).ToList();
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
            find = "*";
        }

        private void DisplayTable()
        {
            string[] table = DataFormatter.MakeExtStatTable(sortedExtStats, numberFormat, showTotals, maxExtLength, MaxRowToShow);

            foreach (string row in table)
            {
                Console.WriteLine(row);
            }
            Console.WriteLine("Unique file extensions: " + extStats.Count);
        }

        private void SaveTable()
        {
            string[] table = DataFormatter.MakeExtStatTable(sortedExtStats, numberFormat, showTotals, maxExtLength, MaxRowToShow);
            File.WriteAllLines("Table.txt", table);
            File.AppendAllLines("Table.txt", new string[] { "Unique file extensions: " + extStats.Count });
        }

        private void SaveCSV()
        {
            string[] csv = DataFormatter.MakeExtStatCSV(sortedExtStats, showTotals, maxRows);
            File.WriteAllLines("Data.csv", csv);
        }

        private void PromptInputPath()
        {
            Console.Write("Enter path of dir listing TXT input file: ");
            string userInput = Console.ReadLine().Replace("\"", "");
            if (userInput == "")
            {
                return;
            }
            filepath = userInput;
            Console.WriteLine();
            ReadData();
            DisplayTable();
        }

        private void ApplyDispCase()
        {
            for (int i = 0; i < extStats.Count; i++)
            {
                if (dispLowercase)
                {
                    extStats[i].Extention = extStats[i].Extention.ToLower();
                }
                else
                {
                    extStats[i].Extention = extStats[i].Extention.ToUpper();
                }
            }
        }

        private void DisplayHelp()
        {
            Console.WriteLine("Commands:");
            Console.WriteLine("help (h) - show this infomation");
            Console.WriteLine("order (o) - sort extensions in the order that they appear in the input file" + IsCurrentSort("order"));
            Console.WriteLine("ext (e) - sort extensions alphabetically" + IsCurrentSort("ext"));
            Console.WriteLine("files (f) - sort by number of files" + IsCurrentSort("files"));
            Console.WriteLine("size (b) - sort by number of bytes" + IsCurrentSort("bytes"));
            Console.WriteLine("average (a) - sort by bytes per file" + IsCurrentSort("bytes per file"));
            Console.WriteLine("total (t) - toggle whether to show totals row" + GetSettingState(showTotals));
            Console.WriteLine("case (c) - toggle file extension case sensitivity" + GetSettingState(caseSensitive));
            Console.WriteLine("disp (d) - toogle file extention display case" + (dispLowercase ? " (lower)" : " (UPPER)"));
            Console.WriteLine("limit (l) - set the maximum extension length that will be displayed" + GetLimitState(maxExtLength));
            Console.WriteLine("find (q) - find a particular file extension" + (find == "*" ? "" : " (" + find + ")"));
            Console.WriteLine("input (i) - enter new path for input file");
            Console.WriteLine("unit (u) - toggle TXT input file size unit between decimal and binary" + GetUnitType());
            Console.WriteLine("save (s) - save table to TXT file");
            Console.WriteLine("csv (v) - save table to CSV file");
            Console.WriteLine("exit (x) - quit the program");
            Console.WriteLine("Type a number to set the max number of extentions to be displayed (0 = all)" + GetLimitState(maxRows));
            Console.WriteLine("Press Enter to generate table");
            Console.WriteLine();
        }

        private string IsCurrentSort(string sort)
        {
            return sortBy == sort ? " (current)" : "";
        }

        private string GetSettingState(bool setting)
        {
            return setting ? " (on)" : " (off)";
        }

        private string GetLimitState(int limit)
        {
            return limit == int.MaxValue ? " (all)" : " (" + limit + ")";
        }

        private string GetUnitType()
        {
            switch (bytesInKB)
            {
                case 1000:
                    return " (decimal)";

                case 1024:
                    return " (binary)";

                default:
                    return "";
            }
        }

        private int MaxRowToShow
        {
            get
            {
                if (find == "*")
                {
                    return maxRows;
                }
                else
                {
                    return 1;
                }
            }
        }

    }
}
