using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int cislo;
        int liche;
        do
        {
            do
            {
                Console.WriteLine("napis csiol pls");
            } while (int.TryParse(Console.ReadLine(), out cislo) == false);
            if (cislo % 2 != 0)
                Console.WriteLine("neni sude");
            else {
                liche = cislo + 1;
                Console.WriteLine("nejblissi vyssi liche cislo je " + liche);
            }
        } while (cislo % 2 != 0);
    }
}