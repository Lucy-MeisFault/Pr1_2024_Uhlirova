using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tiskárna
{
    internal class Tiskárna
    {
        public virtual void Tisk (string s)
        {
            Console.WriteLine("tisknu obsah:       " + s);
        }
    }
}
