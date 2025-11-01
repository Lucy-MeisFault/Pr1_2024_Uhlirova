using System.ComponentModel.Design;
using System.Security.Cryptography;

namespace eshop
{
    internal class Program
    {

        static void Main(string[] args)
        {

            Console.WriteLine("Hello, Shop!");
            menu();
        }
        public static List<IpolozkaKosiku> list = new List<IpolozkaKosiku>();
        public static void menu()
        {

            Elektronika e1 = new Elektronika("Notebook Lenovo", 24999, "Výkonný notebook s 16GB RAM a 512GB SSD.");
            Elektronika e2 = new Elektronika("Mobilní telefon Samsung", 14999, "Moderní smartphone s 120Hz displejem a skvělým fotoaparátem.");
            Elektronika e3 = new Elektronika("Sluchátka Sony", 2999, "Bezdrátová sluchátka s potlačením hluku a dlouhou výdrží baterie.");
            Elektronika e4 = new Elektronika("Monitor Dell", 4999, "24inch Full HD monitor s tenkým rámečkem a věrnými barvami.");
            Obleceni o1 = new Obleceni("Tričko", 499, "Bílé bavlněné tričko s potiskem.");
            Obleceni o2 = new Obleceni("Džíny", 1299, "Tmavě modré džíny s pohodlným střihem.");
            Obleceni o3 = new Obleceni("Mikuina", 899, "Šedá mikina s kapucí a klokankou.");
            Obleceni o4 = new Obleceni("Bunda", 2199, "Zimní bunda s voděodolným povrchem a teplou podšívkou.");

            Kosik kosik = new Kosik();
            kosik.PridejPolozku(o1);
            kosik.PridejPolozku(o3);
            kosik.PridejPolozku(e4);


            list.Add(e1);
            list.Add(e2);
            list.Add(e3);
            list.Add(e4);
            list.Add(o1);
            list.Add(o2);
            list.Add(o3);
            list.Add(o4);


            while (true)
            {

                Console.WriteLine("1: Pridat do kosiku");
                Console.WriteLine("2: odstranit z kosiku");
                Console.WriteLine("3: zobrazit kosik");
                Console.WriteLine("4: end it");



                int i = int.Parse(Console.ReadLine());
                Console.Clear();
                switch (i)
                {
                    case 1:
                        {
                            DoKosiku(kosik);
                            break;
                        }
                    case 2:
                        {
                            ZKosiku(kosik);
                            break;
                        }
                    case 3:
                        {
                            ZobrazitKosik(kosik);
                            break;
                        }
                    case 4:
                        {
                            TheEnd();
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("try again");
                            break;
                        }
                }
                Console.ReadKey();
                Console.Clear();
            }
        }
    
        public static void DoKosiku(Kosik kosik)
        {
            int i = 1;
            foreach (Produkt p in list)
            {
                Console.WriteLine(i + ": " + p.ToString());
                Console.WriteLine();
                i++;
            }
            i = int.Parse(Console.ReadLine());
            kosik.PridejPolozku(list[i - 1]);
            Console.WriteLine("polozka pridana");

        }
        public static void ZKosiku(Kosik kosik)
        {
            int i = 1;
            foreach (Produkt p in list)
            {
                Console.WriteLine(i + ": " + p.ToString());
                Console.WriteLine();
                i++;
            }
            i = int.Parse(Console.ReadLine());
            kosik.OdstranPolozku(i);
            Console.WriteLine("polozka odstranena");
        }
        public static void ZobrazitKosik( Kosik kosik)
        {
            kosik.Vypis();
        }
        public static void TheEnd()
        {
            int i = 0;
            Console.WriteLine(5/i);
        }
    }
}

