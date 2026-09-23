using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zaměstnanec
{
    internal class Zamestnanec
    {
        public string Nazev { get; set; }

        public void Pracuj()
        {
            Console.WriteLine("Zaměstnanec pracuje.");
        }
    }
}
