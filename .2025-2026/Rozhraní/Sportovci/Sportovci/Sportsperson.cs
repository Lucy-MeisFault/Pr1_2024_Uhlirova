using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportovci
{
    internal abstract class Sportsperson
    {
        public abstract void Trenuj();

    }
    class Fotbalista : Sportsperson
    {
        public override void Trenuj()
        {
            Console.WriteLine("Trénuji fotbal?");
        }
    }
    class Basketbalistka : Sportsperson
    {
        public override void Trenuj()
        {
            Console.WriteLine("Trénuji basketbal.");
        }
    }
}
