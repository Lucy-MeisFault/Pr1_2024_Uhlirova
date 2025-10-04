using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Správa_knihovny
{
    internal class Kniha
    {
        public string Nazev { get; set; }
        public string Autor { get; set; }
        public int RokVydani { get; set; }
        public int PocetStran { get; set; }
        public void VypisInformace()
        {
            Console.WriteLine(Nazev + ", " + Autor + ", " + RokVydani + ", " + PocetStran + " strann");
        }
    }
}
