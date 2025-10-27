using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zamestnanci
{
    internal abstract class Zamestnanec
    {


        public string jmeno {  get; set; }
        public int plat {  get; set; }
        public abstract void Pracuj();

    }
    class programator : Zamestnanec
    {
        public programator(string Jmeno, int Plat)
        {
            jmeno = Jmeno;
            plat = Plat;
        }
        public string jmeno { get; set; }
        public int plat { get; set; }
        public override void Pracuj()
        {
            Console.WriteLine("jsem programator, " + jmeno + " a vydelavam " + plat + "Kc.");
        }
    }

    class ucitelka : Zamestnanec
    {
        public ucitelka(string Jmeno, int Plat)
        {
            jmeno = Jmeno;
            plat = Plat;
        }
        public string jmeno { get; set; }
        public int plat { get; set; }
        public override void Pracuj()
        {
            Console.WriteLine("jsem ucitelka, " + jmeno + " a vydelavam " + plat + "Kc.");
        }
    }
}
