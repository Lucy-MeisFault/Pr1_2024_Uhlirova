using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int sirkyNaStole = 21;
        int odebrani;
        bool iwin;
        Random generator = new Random();

        while (true)
        {
            Console.WriteLine("Na stole je " + sirkyNaStole + " zápalek. Kolik bere hráč 1?");
            do
            {
                Console.WriteLine("kolik sirek odebere hrac 1?");
            } while (int.TryParse(Console.ReadLine(), out odebrani) == false || odebrani >= 4 || odebrani <= 0);

            sirkyNaStole = sirkyNaStole - odebrani;
            if (sirkyNaStole <= 0)
            {
                iwin = false;
                break;
            }

            Console.WriteLine("Na stole je " + sirkyNaStole + " zápalek. Kolik bere hráč 2?");
            odebrani = generator.Next(1, 4);
            Console.WriteLine(odebrani);

            sirkyNaStole = sirkyNaStole - odebrani;
            if (sirkyNaStole <= 0)
            {
                iwin = true;
                break;
            }
        }

        if (iwin == false) Console.WriteLine("you lose.");
        else Console.WriteLine("you win!");
    }
}