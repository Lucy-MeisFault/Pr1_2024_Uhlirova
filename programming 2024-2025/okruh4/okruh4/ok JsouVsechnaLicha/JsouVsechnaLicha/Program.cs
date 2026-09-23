using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int pocet;
        int novecislo = 0;
        do {
            Console.WriteLine("kolik cisel si prejete?");
        } while (int.TryParse(Console.ReadLine(), out pocet) == false);

        Console.WriteLine("davej cislo nebot je potrebuji");

        for (int i = 0; i < pocet; i++)
        {
            novecislo = int.Parse(Console.ReadLine());
            if (novecislo % 2 == 0) break;
        }

        if (novecislo % 2 == 0) Console.WriteLine("jsou sude, tudiz jste selhali.");
        else Console.WriteLine("jo jsou liche");
    }
}