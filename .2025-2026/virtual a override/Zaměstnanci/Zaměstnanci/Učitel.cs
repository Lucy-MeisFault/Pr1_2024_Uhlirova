using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zaměstnanci
{
    internal class Učitel : Zaměstnanec
    {
        public override void Pracuj()
        {
            Console.WriteLine("Učitel učí.");
        }
    }
}
