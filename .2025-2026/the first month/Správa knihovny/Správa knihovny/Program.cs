using Správa_knihovny;

class Program
{
    static Knihovna kn = new Knihovna();

    static void Main()
    {
        kn.Nazev = "Mestska knihovna"; //dummy data zase
        kn.PridejKnihu(new Kniha { Nazev = "1984", Autor = "Orwell", RokVydani = 1949, PocetStran = 328 });
        kn.PridejKnihu(new Kniha { Nazev = "Mistr a Marketa", Autor = "Bulgakov", RokVydani = 1967, PocetStran = 384 });
        kn.PridejKnihu(new Kniha { Nazev = "Malik", Autor = "AutorA", RokVydani = 2001, PocetStran = 200 });
        kn.PridejKnihu(new Kniha { Nazev = "Pribeh", Autor = "AutorB", RokVydani = 2010, PocetStran = 150 });
        kn.PridejKnihu(new Kniha { Nazev = "Ucitel", Autor = "AutorA", RokVydani = 1999, PocetStran = 220 });
        kn.PridejKnihu(new Kniha { Nazev = "Kucharka", Autor = "AutorC", RokVydani = 2015, PocetStran = 120 });
        kn.PridejKnihu(new Kniha { Nazev = "Cesta", Autor = "AutorD", RokVydani = 2005, PocetStran = 310 });
        kn.PridejKnihu(new Kniha { Nazev = "Detektivka", Autor = "AutorE", RokVydani = 2018, PocetStran = 410 });
        kn.PridejKnihu(new Kniha { Nazev = "Povidky", Autor = "AutorF", RokVydani = 1995, PocetStran = 260 });
        kn.PridejKnihu(new Kniha { Nazev = "Romance", Autor = "AutorG", RokVydani = 2020, PocetStran = 180 });

        while (true)
        {

            Console.WriteLine("1: pridat knihu");
            Console.WriteLine("2: odebrat knihu");
            Console.WriteLine("3: najit knihu podle nazvu");
            Console.WriteLine("4: najit knihy podle autora");
            Console.WriteLine("5: vypsat vsechny knihy");
            Console.WriteLine("6: konec");

            string volba = Console.ReadLine();
            Console.Clear();

            switch (volba)
            {
                case "1":
                    PridejKnihu();
                    break;
                case "2":
                    OdeberKnihu();
                    break;
                case "3":
                    NajdiPodleNazvu();
                    break;
                case "4":
                    NajdiPodleAutora();
                    break;
                case "5":
                    Vypis();
                    break;
                case "6":
                    return;
            }
        }
    }

    static void PridejKnihu()
    {
        Kniha k = new Kniha();
        Console.WriteLine("Zadej nazev:");
        k.Nazev = Console.ReadLine();

        Console.WriteLine("Zadej autora:");
        k.Autor = Console.ReadLine();

        Console.WriteLine("Zadej rok vydani:");
        int.TryParse(Console.ReadLine(), out int rv);
        k.RokVydani = rv;

        Console.WriteLine("Zadej pocet stran:");
        int.TryParse(Console.ReadLine(), out int ps);
        k.PocetStran = ps;

        kn.PridejKnihu(k);
        Console.WriteLine("Kniha pridana.");
    }

    static void OdeberKnihu()
    {
        Console.WriteLine("nazev knihy k odebrani:");
        string n = Console.ReadLine();
        kn.OdeberKnihu(n);
    }

    static void NajdiPodleNazvu()
    {
        Console.WriteLine("Zadej nazev knihy:");
        string n = Console.ReadLine();
        var found = kn.NajdiKnihuPodleNazvu(n);
        found.VypisInformace();

    }

    static void NajdiPodleAutora()
    {
        Console.WriteLine("Zadej autora:");
        string a = Console.ReadLine();
        kn.VypisKnihyOdAutora(a);
    }

    static void Vypis()
    {
        kn.VypisVsechnyKnihy();
    }
}
