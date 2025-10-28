using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2A_2526_OOPATM
{
    internal class FileManager
    {
        private static string _accInfoLoc = @"C:\Users\Lenidar\source\repos\OOP2A_2526_OOPATM\OOP2A_2526_OOPATM\bin\Debug\Accounts.csv";
        private static string _reciptsLoc = @"C:\Users\Lenidar\source\repos\OOP2A_2526_OOPATM\OOP2A_2526_OOPATM\bin\Debug\Recipts\";

        public static void AccountCheck()
        {
            if(!File.Exists(_accInfoLoc))
                File.Create(_accInfoLoc).Close();
        }

        public static List<string> FileRead()
        {
            List<string> raw = new List<string>();

            try
            {
                using (StreamReader sr = new StreamReader(_accInfoLoc))
                {
                    string line = "";
                    while ((line = sr.ReadLine()) != null)
                    {
                        raw.Add(line);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
            }

            return raw;
        }

        public static void FileWrite(List<string> things)
        {
            using (StreamWriter sw = new StreamWriter(_accInfoLoc, false))
            {
                foreach(string thing in things)
                    sw.WriteLine(thing);
            }
        }

        public static void ReciptWrite(string ID, string name, string balance, string message)
        {
            using (StreamWriter sw = new StreamWriter(_reciptsLoc + ID + ".txt", false))
            {
                sw.WriteLine($"Account ID: {ID}");
                sw.WriteLine($"Account Name: {name}");
                sw.WriteLine(message);
                sw.WriteLine($"Balance: {balance}");
            }
        }
    }
}
