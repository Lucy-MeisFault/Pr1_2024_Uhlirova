using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hhhhhh
{
    internal class Rezervace
    {
        private Klient k;
        private Veterinar v;
        private string duvodNavstevy;
        private bool navstiveno;
        private Zvire z;
        public Rezervace(Klient k, Veterinar v, string duvodNavstevy, bool navstiveno, Zvire z)
        {
            this.k = k;
            this.v = v;
            this.duvodNavstevy = duvodNavstevy;
            this.navstiveno = navstiveno;
            this.z = z;
        }
        public override string ToString()
        {
            if (navstiveno)
        return $"{k.ToString()}, {v.ToString()}, {z.ToString()}. {duvodNavstevy}. vyrizeno.";
            else
        return $"{k.ToString()}, {v.ToString()}, {z.ToString()}. {duvodNavstevy}. nevyrizeno.";
        }
        public bool Getnavstiveno()
        { return navstiveno ; }
        public Klient GetKlient()
        {
            return k;
        }
    }
}
