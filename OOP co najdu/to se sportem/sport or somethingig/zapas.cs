using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sport_or_somethingig
{
    internal class zapas
    {
        private string lokace;
        private string cas;
        private string club1;
        private string club2;
        private string vyherce;
        public zapas(string lokace, string cas, string club1, string club2, string vyherce)
        {
            this.lokace = lokace;
            this.cas = cas;
            this.club1 = club1;
            this.club2 = club2;
            this.vyherce = vyherce;
        }
        public string GetInfo()
        {
            return $"Zápas: {club1} vs {club2} v {lokace} v {cas}, vítěz: {vyherce}";
        }

        public string GetVyherce()
        {
            return vyherce;
        }
    }
}
