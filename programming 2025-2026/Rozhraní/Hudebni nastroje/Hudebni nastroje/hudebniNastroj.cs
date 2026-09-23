using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hudebni_nastroje
{
    internal abstract class hudebniNastroj
    {
        public abstract void Hraj();
    }
    class Kytara : hudebniNastroj {
        public override void Hraj()
        {
            Console.WriteLine("epic guitar riff");
        }
    }
    class Buben : hudebniNastroj {
        public override void Hraj()
        {
            Console.WriteLine("badumm tss");
        }
    }

}
