using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eshop
{
    internal abstract class Produkt
    {
        public int Cenaproduktu;
        public string Nazevproduktu;
        public abstract void ZobrazInfo(); 
    }
    class Elektronika : Produkt, IpolozkaKosiku
    {
        public int Cenaproduktu {  get; set; }
        public string Nazevproduktu { get; set; }

        public string Popisproduktu { get; set; }

        public Elektronika(string nazevproduktu, int cenaproduktu, string popisproduktu)
        {
            Cenaproduktu = cenaproduktu;
            Nazevproduktu = nazevproduktu;
            Popisproduktu = popisproduktu;
        }
        public override void ZobrazInfo()
        {
            Console.WriteLine(Nazevproduktu + ": " + Cenaproduktu + "Kc");
            Console.WriteLine(Popisproduktu);
        }
        public override string ToString()
        {
            return (Nazevproduktu + ": " + Cenaproduktu + "   " + Popisproduktu);
        }
    }
    class Obleceni : Produkt, IpolozkaKosiku
    {
        public int Cenaproduktu { get; set; }
        public string Nazevproduktu { get; set; }

        public string Popisproduktu { get; set; }


        public Obleceni(string nazevproduktu, int cenaproduktu, string popisproduktu)
        {
            Cenaproduktu = cenaproduktu;
            Nazevproduktu = nazevproduktu;
            Popisproduktu = popisproduktu;
        }
        public override void ZobrazInfo()
        {
            Console.WriteLine(Nazevproduktu + ": " + Cenaproduktu + "Kc");
            Console.WriteLine(Popisproduktu);
        }
        public override string ToString()
        {
            return (Nazevproduktu + ": " + Cenaproduktu + "   " + Popisproduktu);
        }
    }
    class Kosik
    {
     public List<IpolozkaKosiku> ProduktList { get; set; } = new List<IpolozkaKosiku>();
        public void PridejPolozku(IpolozkaKosiku ipolozkaKosiku)
        {
            ProduktList.Add(ipolozkaKosiku);
        }
        public void OdstranPolozku(int i)
        {
            ProduktList.RemoveAt(i - 1);
        }
        public void Vypis()
        {
            foreach (IpolozkaKosiku o in ProduktList)
            {
                Console.WriteLine(o.ToString());
                Console.WriteLine();
            }
            int i = 0;
            foreach (IpolozkaKosiku o in ProduktList)
            {
                i += o.Cenaproduktu;
            }
            Console.WriteLine();
            Console.WriteLine("Cena dohromady: " + i + "Kc");
        }
    }



}
