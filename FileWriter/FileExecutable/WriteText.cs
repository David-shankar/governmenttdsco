using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApptds.FileWriter.FileExecutable
{
    public class WriteText
    {
        private BHCreateFile bHCreateFile;


        public void WriteToFile(string filePath)
        {
            bHCreateFile = new BHCreateFile();
            string[] lines = bHCreateFile.CreateFile();
            System.IO.File.WriteAllLines(filePath, lines);
        }
    }
}
