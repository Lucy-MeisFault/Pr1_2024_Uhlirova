using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sport_or_somethingig
{
    internal class Klub
    {
        private string jmenoklubu;
        private List<hrac> hraciklubu;
        public Klub(string jmenoklubu, List<hrac> hraciklubu)
        {
            this.jmenoklubu = jmenoklubu;
            this.hraciklubu = hraciklubu;
        }
        public void Info() 
        {
            Console.WriteLine(jmenoklubu);
            Console.WriteLine("hraci klubu " + jmenoklubu);
        foreach (var hrac in hraciklubu)
                Console.WriteLine(hrac + ", ");
        }
        public string GetJmeno()
        {
            return this.jmenoklubu;
        }
        public void pridathrace(hrac hrac)
        {
            hraciklubu.Add(hrac);
            Console.WriteLine("pridano");
        }
    }
}
