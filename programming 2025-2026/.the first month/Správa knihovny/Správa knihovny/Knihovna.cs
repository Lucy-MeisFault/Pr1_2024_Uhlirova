using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Správa_knihovny
{
    internal class Knihovna
    {
        public string Nazev { get; set; }
        public List<Kniha> Knihy { get; set; } = new List<Kniha>();
        public void PridejKnihu(Kniha k)
        {
            Knihy.Add(k);
        }
        public bool OdeberKnihu(string nazev)
        {
          
            var kn = Knihy.FirstOrDefault(x => x.Nazev == nazev);
            if (kn != null)
            {
                Knihy.Remove(kn);
                return true;
            }
            return false;
        }
        public void VypisVsechnyKnihy()
        {
            foreach (var k in Knihy) k.VypisInformace();
        }
        public Kniha NajdiKnihuPodleNazvu(string nazev)
        {
            return Knihy.FirstOrDefault(x => x.Nazev == nazev);
        }
        public void VypisKnihyOdAutora(string autor)
        {
            var seznam = Knihy.Where(x => x.Autor == autor).ToList();
            foreach (var k in seznam) k.VypisInformace();
        }
    }
}
