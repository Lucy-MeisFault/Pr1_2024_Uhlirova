using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sport_or_somethingig
{
    internal class hrac
    {
        private string jmeno;
        public hrac(string jmeno)
        {
            this.jmeno = jmeno; 
        }
        public override string ToString()
        {
            return jmeno;
        }
    }
}
