namespace sport_or_somethingig
{
    internal class Program
    {
        static void Main(string[] args)
        {
            historie historie = new historie();
            List<Klub> kluby = new List<Klub>();
            int choice;
            do
            {   Console.Clear();
                Console.WriteLine("menu");
                Console.WriteLine("1: pridat zapas");
                Console.WriteLine("2: vypis zapasu");
                Console.WriteLine("3: pridat klub");
                Console.WriteLine("4: pridat hrace do klubu");
                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        string lokace;
                        string cas;
                        string klub1;
                        string klub2;
                        string vyherce;
                        Console.WriteLine("zadejte klub1");
                        klub1 = Console.ReadLine();

                        Console.WriteLine("zadejte klub2");
                        klub2 = Console.ReadLine();

                        Console.WriteLine("zadejte vyherce");
                        vyherce = Console.ReadLine();

                        Console.WriteLine("zadejte lokaci");
                        lokace = Console.ReadLine();

                        Console.WriteLine("zadejte cas");
                        cas = Console.ReadLine();
                        
                        zapas zapas1 = new zapas(lokace, cas, klub1, klub2, vyherce);
                        historie.pridatzapas(zapas1);
                        Console.ReadKey();
                        break;

                    case 2:
                        historie.VypisZapasy();
                        Console.ReadKey();
                        break;
        
                    case 3:
                        string jmenoklubu;
                        Console.WriteLine("zadejte jmeno klubu");
                        jmenoklubu = Console.ReadLine();

                        Console.WriteLine("zadavejte hrace, az budete spokojeni zadejte x");
                        List<hrac> listhracu = new List<hrac>();
                        string input;
                        do
                        {
                            input = Console.ReadLine();
                            if (input != "x")
                            {
                                hrac hrac1 = new hrac(input);
                                listhracu.Add(hrac1);
                            }
                        } while (input != "x");
                        Klub novyklub = new Klub(jmenoklubu, listhracu);
                        kluby.Add(novyklub);
                        break;
                    
                    case 4:

                        Console.WriteLine("zadejte jmeno existujiciho klubu");
                        string clubName = Console.ReadLine();

                        Klub existingClub = kluby.Find(club => club.GetJmeno() == clubName);
                        if (existingClub != null) 
                        {
                            Console.WriteLine("zadejte jmeno hrace na pridani");
                            string playerName = Console.ReadLine();
                            hrac newPlayer = new hrac(playerName);
                            existingClub.pridathrace(newPlayer);
                            Console.WriteLine($"Player '{playerName}' successfully added to club '{clubName}'.");
                        }
                        else
                        {
                            Console.WriteLine("klub nenalezen.");
                            Console.ReadKey();
                        }
                        break;
                        
                }
            } while (true);
        }
    }
}
