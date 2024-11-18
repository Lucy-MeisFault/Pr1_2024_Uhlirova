using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int cislo;
    do
        {
            Console.WriteLine("zadej cislo");
        }while (int.TryParse(Console.ReadLine(), out cislo) == false);
        Console.WriteLine(cislo);
    }
}