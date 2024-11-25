using System;
using System.Security.Cryptography.X509Certificates;

class MainClass
{
    public static void Main(string[] args)
    {
        int cislo;
        int soucet = 0;

        Console.WriteLine("dej mi cisla prosimte");
        for (int i = 0; i < 10; i++)
        {
            do { } while (int.TryParse(Console.ReadLine(), out cislo) == false); //ja nevim proc to tak je ale funguje to

            if (i % 2 != 0) soucet += cislo;
        }
        Console.WriteLine("soucet je " + soucet);
    }
}