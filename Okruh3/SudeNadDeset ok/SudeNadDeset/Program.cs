using System;

class MainClass
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Zadej sudé číslo větší než deset:");
            int cislo = int.Parse(Console.ReadLine());

            if (cislo > 10 && cislo % 2 == 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("bad girl >:(");
            }
        }
        Console.WriteLine("yay u good");
    }
}