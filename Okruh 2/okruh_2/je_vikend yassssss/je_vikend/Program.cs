using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // sem přijde váš kód      
        Console.WriteLine("zadej pradi dne");
        int den = int.Parse(Console.ReadLine());
        if (den < 6 && den > 0)
            Console.WriteLine("neni vykend");
        if (den == 6 || den == 7)
            Console.WriteLine("je vykend");
        if (den > 7 || den < 1) Console.WriteLine("tolik dnu neni ani to nezkousej");
    }
}