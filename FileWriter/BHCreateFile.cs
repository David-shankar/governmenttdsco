using ConsoleApptds.MOdels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ConsoleApptds.FileWriter
{
    public class BHCreateFile
    {

        BHModel bHModel = new BHModel
        {
            Tan = "Ramalingam",
            Name = "456465",
            Address = "fhsfsjkfjkshfjsdf",
            Phone = "6381574903"
        };
        public string[] CreateFile() => [bHModel.Tan, bHModel.Name, bHModel.Address, bHModel.Phone];
    }
}
