using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // sem přijde váš kód      
        Console.WriteLine("Zadej číslo!!!!!!!!!!!!!!");
        int a = int.Parse(Console.ReadLine());
        bool nula = a == 0;
        if (nula) { Console.WriteLine("číslo je nula"); }
        if (a > 0) { Console.WriteLine("číslo je kladné"); }
        if (a < 0) { Console.WriteLine("číslo je záporné"); }
    }
}