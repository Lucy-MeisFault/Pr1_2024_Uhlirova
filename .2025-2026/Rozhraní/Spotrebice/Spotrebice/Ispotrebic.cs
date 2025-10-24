using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spotrebice
{
    internal interface Ispotrebic
    {
        void ZapojDoSite();
        void OdpojOdSite();
    }
    class Lednice : Ispotrebic {
        public void ZapojDoSite() {
            Console.WriteLine("Vaše lednice běží.");
        }
        public void OdpojOdSite() {
            Console.WriteLine("vaše lednice už neuteče.");
        }

    }
    class Pracka : Ispotrebic {
    public void ZapojDoSite() {
            Console.WriteLine("Pračka je zapojena.");
        }
        public void OdpojOdSite() {
            Console.WriteLine("pračka už není zapojena.");
        }
    }
}
