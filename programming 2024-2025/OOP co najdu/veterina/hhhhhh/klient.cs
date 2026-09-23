using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hhhhhh
{
    internal class Klient
    {
        private string jmeno;
        private string adresa;
        private string telefon;
        private List<Zvire> zvirata;
        public Klient (string jmeno, string adresa, string telefon, List<Zvire> zvirata) 
        {
        this.jmeno = jmeno;
        this.adresa = adresa;
        this.telefon = telefon;
        this.zvirata = zvirata;
        }
        public override string ToString()
        {
            return jmeno;
        }
        public string GetJmeno()
        {
            return jmeno;
        }
        public void PridatZvire(Zvire noveZvire)
        {
            zvirata.Add(noveZvire);
        }
        public List<Zvire> GetZvirata()
        {
            return zvirata;
        }
    }
}
