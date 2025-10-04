using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto_a_Autopark
{
    internal class Autopark
    {
        private List<Auto> auta = new List<Auto>();
        public void PridejAuto(Auto a)
        {
            auta.Add(a);
        }
        public bool OdeberAuto(string znacka, string model)
        {
            var na = auta.Find(x => x.Znacka == znacka && x.Model == model);
            if (na != null)
            {
                auta.Remove(na);
                return true;
            }
            return false;
        }
        public void Vypis()
        {
            foreach (var a in auta)
            {
                Console.WriteLine(a.ToString());
            }
        }
    }
}
