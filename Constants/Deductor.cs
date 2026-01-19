using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApptds.Constants
{
    public class Deductor
    {
       public Dictionary<string,string> deductors = new Dictionary<string, string>()
        {
            {"Central Government","1"},
            {"State Government","2"},
            {"Statury Body(Central Govt)","3"},
            {"Statury Body(State Govt)","4"},
            {"Autonomous Body(Central Govt)" ,"5"},
            {"Autonomous Body(State Govt)","6"},
            {"Local Authority(Central Govt)","7"},
            {"Local Authority(State Govt)","8"},
            {"Company","9"},
            {"Branch / Division of Company","10"},
            {"Association of Person (AOP)","11"},
            {"Association of Person (Trust)","12"},
            {"Artificial jurdical Person","13"},
           {"Body of Individuals","14" },
           {"Individuals/HUF","15" },
           {"Firm","16" }
        };
    }
}
