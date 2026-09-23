using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doprava
{
    internal interface Ivozidlo
    {
        public void Nastartuj();
        public void Zastav();
    }
    class Motocykl : Ivozidlo
    {
        public void Nastartuj() 
        {
            Console.WriteLine("Motorka jede");
        }
        public void Zastav() 
        {
            Console.WriteLine("Už nejede.");
        }
    }
    class Vlak : Ivozidlo 
    {
        public void Nastartuj()
        {
            Console.WriteLine("Vlak číslo 983 provozovate České dráhy do stanice Praha Hlavní nádraží odjíždí z nástupiště číslo 7.");
        }
        public void Zastav()
        {
            Console.WriteLine("Vlak bude zpožděn z důvodu mimořádné události.");
        }
    }
}
