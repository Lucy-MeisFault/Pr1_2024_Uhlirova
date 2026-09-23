using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dopravní_prostředky
{
    internal class Auto : Dopravní_prostředek
    {
        public override void Jízda()
        {
            Console.WriteLine("Auto jede po silnici.");
        }
    }
}
