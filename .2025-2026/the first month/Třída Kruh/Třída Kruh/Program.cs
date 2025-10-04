using System;
using Třída_Kruh;


class Program
{
    static void Main()
    {
        Kruh jeremy = new Kruh();
        Console.WriteLine("Zadej polomer kruhu:");
        string v = Console.ReadLine();
        double r = double.Parse(v);

        
            jeremy.Polomer = r;
            double obvod = jeremy.Obvod();
            double obsah = jeremy.Obsah();
            Console.WriteLine("Obvod: " + obvod);
            Console.WriteLine("Obsah: " + obsah);

    }
}
