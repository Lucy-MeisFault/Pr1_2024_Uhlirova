using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tiskárna
{
    internal class Barevná_tiskárna : Tiskárna
    {
        public override void Tisk(string s)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("tisknu barevný obsah:       " + s);
            Console.ForegroundColor= ConsoleColor.White;
        }
    }
}
