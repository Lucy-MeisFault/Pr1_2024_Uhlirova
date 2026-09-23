using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sport_or_somethingig
{
    internal class historie
    {
        private List<zapas> zapasy;


        public historie()
        {
            zapasy = new List<zapas>();
        }
        public void pridatzapas(zapas zapas)
        {
            zapasy.Add(zapas);
            Console.WriteLine("pridano");
        }
        public void VypisZapasy()
        {
            foreach (zapas z in zapasy)
            {
                Console.WriteLine(z.GetInfo());
            }
        }
    }
}
