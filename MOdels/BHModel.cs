using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApptds.Constants;
using ConsoleApptds.Enums;

namespace ConsoleApptds.MOdels
{
    public class BHModel
    {
        public string Tan { get; set; }
        public string? AccountNumber { get; set; } 
        public string? Branch { get; set; }  
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public Quarter Quarter { get; set; }

        public string? deductorstate { get; set;}

        public string stateName { get; set; }



    }
}
