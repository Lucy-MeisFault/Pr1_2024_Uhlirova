using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hhhhhh
{
    internal class Zvire
    {
        private string jmeno;
        private string druh;
        private int vek;
        public Zvire(string jmeno, string druh, int vek)
        {
            this.jmeno = jmeno;
            this.druh = druh;
            this.vek = vek;
        }
        public override string ToString() 
        {
            return jmeno;
        }
    }
}
