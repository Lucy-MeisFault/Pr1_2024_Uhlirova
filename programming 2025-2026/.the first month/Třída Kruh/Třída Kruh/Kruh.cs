using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Třída_Kruh
{
    internal class Kruh
    {
        public double Polomer { get; set; }
        public double Obvod()
        {
            return 2 * 3.14 * Polomer;
        }
        public double Obsah()
        {
            return 3.14 * Polomer * Polomer;
        }
    }
}
