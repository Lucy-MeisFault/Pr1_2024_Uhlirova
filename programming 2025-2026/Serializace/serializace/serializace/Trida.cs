using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serializace
{
    public class Trida
    {
        public string Nazev { get; set; }
        public List<Student> SeznamStudentu { get; set; }

        public Trida() { }

        public Trida(string nazev, List<Student> seznam)
        {
            Nazev = nazev;
            SeznamStudentu = seznam;
        }
    }

}
