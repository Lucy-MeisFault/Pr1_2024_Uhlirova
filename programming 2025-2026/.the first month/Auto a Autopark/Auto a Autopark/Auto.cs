using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto_a_Autopark
{
    internal class Auto
    {
        public string Znacka { get; set; }
        public string Model { get; set; }
        public int RokVyroby { get; set; }
        public int NajeteKilometry { get; set; }
        public override string ToString()
        {
            return Znacka + " " + Model + " " + RokVyroby + "km:" + NajeteKilometry;
        }
    }
}
