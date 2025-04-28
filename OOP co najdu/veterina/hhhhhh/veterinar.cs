using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hhhhhh
{
    internal class Veterinar
    {
        private string jmeno;
        private string specializace;
        public Veterinar(string jmeno, string specializace)
        {
             this.jmeno = jmeno;
            this.specializace = specializace;
        }
        public override string ToString()
        {
            return jmeno;
        }
        public string GetJmeno()
        {
           return jmeno;
        }
    }
}
