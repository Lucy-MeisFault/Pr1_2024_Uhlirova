using System.Threading.Channels;

namespace hhhhhh
{
    internal class Program
    {

        public static List<Rezervace> terminy = new List<Rezervace>();
        public static List<Klient> klienti = new List<Klient>();
        public static List<Veterinar> veterinari = new List<Veterinar>();

        static void Main(string[] args)
        {
            veterinari.AddRange(new List<Veterinar>
{
    new Veterinar("MUDr. Nováková", "psy"),
    new Veterinar("MUDr. Svoboda", "kočky"),
    new Veterinar("MUDr. Dvořák", "exotická zvířata")
});

            Zvire pes = new Zvire("Rex", "pes", 5);
            Zvire kocka = new Zvire("Micka", "kočka", 3);
            Zvire papousek = new Zvire("Kvido", "papoušek", 2);

            klienti.AddRange(new List<Klient>
{
    new Klient("Anna Procházková", "Praha 4", "777123456", new List<Zvire> { pes }),
    new Klient("Jan Nový", "Brno", "605987654", new List<Zvire> { kocka, papousek })
});

            terminy.AddRange(new List<Rezervace>
{
    new Rezervace(klienti[0], veterinari[0], "očkování", false, pes),
    new Rezervace(klienti[1], veterinari[1], "kontrola", false, kocka)
});

            

            int volba;
            bool pokracovat = true;
            while (pokracovat)
            {
                Console.WriteLine("OK");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("----------MENU----------");
                Console.WriteLine();
                Console.WriteLine("1: Novy termin");
                Console.WriteLine("2: Novy klient");
                Console.WriteLine("3: Nove zvire");
                Console.WriteLine("4: novy veterinar");
                Console.WriteLine("5: vypis klientu");
                Console.WriteLine("6: vypis veterinaru");
                Console.WriteLine("7: vypis reservaci");
                Console.WriteLine("8: konec");
                Console.WriteLine("9: navsteva");


                while (int.TryParse(Console.ReadLine(), out volba) == false || volba > 9 || volba < 1)
                { }
                Console.Clear();

                switch (volba)
                {
                    case 1:
                        Console.WriteLine("1: Novy termin");
                        NovyTermin();
                        break;


                    case 2:
                        Console.WriteLine("2: Novy klient");
                        NovyKlient();
                        break;


                    case 3:
                        Console.WriteLine("3: Nove zvire");
                        NoveZvire(null);
                        break;


                    case 4:
                        Console.WriteLine("4: novy veterinar");
                        NovyVeterinar();
                        break;


                    case 5:
                        Console.WriteLine("5: vypis klientu");
                        VypisKlienty();
                        break;


                    case 6:
                        Console.WriteLine("6: vypis veterinaru");
                        VypisVeterinare();
                        break;




                    case 7:
                        Console.WriteLine("7: vypis reservaci");
                        VypisTerminy();
                        break;



                    case 8:
                        Console.WriteLine("8: konec");
                        pokracovat = false;
                        break;

                    case 9:
                        Console.WriteLine("9: navsteva");
                        Navsteva();
                        break;
                }
            }
        }
        public static void NovyTermin()
        {
            Console.WriteLine("zadejte duvod navstevy");
            string duvod = Nacteni();

            bool navstiveno = false;
            Console.WriteLine("zadejte klienta");
            string klient = Nacteni();
            Klient klienttemp = klienti.FirstOrDefault(k => k.GetJmeno() == klient);

            if (klienttemp == null)
            {
                Console.WriteLine("Klient nebyl nalezen.");
                return;
            }

            Console.WriteLine("zadejte veterinare");
            string veterinar = Nacteni();
            Veterinar veterinartemp = veterinari.FirstOrDefault(v => v.GetJmeno() == veterinar);

            if (veterinartemp == null)
            {
                Console.WriteLine("veterinar nebyl nalezen.");
                return;
            }
            List<Zvire> zvirataKlienta = klienttemp.GetZvirata();

            if (zvirataKlienta.Count == 0)
            {
                Console.WriteLine("Klient nema zadna zvirata.");
                return;
            }

            Console.WriteLine("vyberte zvire klienta");
            for (int i = 0; i < zvirataKlienta.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + zvirataKlienta[i]);

            }
            Console.WriteLine("vyberte zvire klienta");
            int volba;
            while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > zvirataKlienta.Count)
            {
                Console.WriteLine("Zadejte cislo.");
            }
            Zvire zviretemp = zvirataKlienta[volba - 1];
            Rezervace novaRezervace = new Rezervace(klienttemp, veterinartemp, duvod, navstiveno, zviretemp);
            terminy.Add(novaRezervace);
        }
        public static void NovyKlient()
        {

            Console.WriteLine("Zadejte jmeno:");
            string jmeno = Nacteni();

            Console.WriteLine("Zadejte adresu:");
            string adresa = Nacteni();

            Console.WriteLine("Zadejte telefon:");
            string telefon = Nacteni();

            Klient novyKlient = new Klient(jmeno, adresa, telefon, new List<Zvire>());
            klienti.Add(novyKlient);

            Console.WriteLine("zadejte pocet zvirat");
            int pocet;
            while (!int.TryParse(Console.ReadLine(), out pocet))
            {
                Console.WriteLine("Zadejte cislo.");
            }
            for (int i = 0; i < pocet; i++)
            {
                NoveZvire(jmeno);
            }
        }
        public static void NoveZvire(string klient)
        {
            if (klient == null)
            {
                Console.WriteLine("ci je to zvire");
                klient = Nacteni();
            }

            Klient klienttemp = klienti.FirstOrDefault(k => k.GetJmeno() == klient);

            if (klienttemp == null)
            {
                Console.WriteLine("Klient nebyl nalezen.");
                return;
            }
            Console.WriteLine("co je to za druh");
            string druh = Nacteni();
            Console.WriteLine("kolik mu je let");
            int vek;
            while (!int.TryParse(Console.ReadLine(), out vek))
            {
                Console.WriteLine("Zadejte cislo.");
            }
            Console.WriteLine("jak se jmenuje");
            string jmeno = Nacteni();
            Zvire noveZvire = new Zvire(jmeno, druh, vek);
            klienttemp.PridatZvire(noveZvire);
        }
        public static void NovyVeterinar()
        {
            Console.WriteLine("zadejte jmeno");
            string jmeno = Nacteni();
            Console.WriteLine("zadejte specializaci");
            string specializace = Nacteni();
            new Veterinar(jmeno, specializace);
            Veterinar novyVeterinar = new Veterinar(jmeno, specializace);
            veterinari.Add(novyVeterinar);
        }
        public static void VypisKlienty()
        {
            if (klienti.Count > 0)
                foreach (var k in klienti)
                    Console.WriteLine(k);
            else Console.WriteLine("nejsou zadni klienti");
        }
        public static void VypisTerminy()
        {
            if (terminy.Count > 0)
                foreach (var t in terminy)
                    Console.WriteLine(t);
            else Console.WriteLine("nejsou zadane zadne reservace");
        }
        public static void VypisVeterinare()
        {
            if (veterinari.Count > 0)
                foreach (var v in veterinari)
                {
                    Console.WriteLine(v);
                }
            else Console.WriteLine("nejsou zadane zadne reservace");
        }
        public static string Nacteni()
        {
            string s = Console.ReadLine();
            while (string.IsNullOrEmpty(s))
            {
                Console.WriteLine("zadejte znovu");
                s = Console.ReadLine();
            }
            return s;
        }
        public static void Navsteva()
        {
            Console.WriteLine("Zadejte jmeno klienta pro návštěvu:");
            string klientJmeno = Nacteni();

            // Find the client
            Klient klienttemp = klienti.FirstOrDefault(k => k.GetJmeno() == klientJmeno);
            if (klienttemp == null)
            {
                Console.WriteLine("Klient nebyl nalezen.");
                return;
            }

            // Find the first reservation for the client that hasn't been visited yet
            Rezervace rezervace = terminy.FirstOrDefault(t => t.GetKlient() == klienttemp && !t.Getnavstiveno());

            if (rezervace == null)
            {
                Console.WriteLine("Není žádná nevyřízená rezervace pro tohoto klienta.");
                return;
            }
        }
    }
}
