using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // sem přijde váš kód      
        Console.WriteLine("Zadejte číslo:");
        int cislo = int.Parse(Console.ReadLine());
        bool sudy = cislo % 2 == 0;

        if (sudy) { Console.WriteLine("Číslo je sudé."); }
        else Console.WriteLine("Číslo je liché.");

    }
}