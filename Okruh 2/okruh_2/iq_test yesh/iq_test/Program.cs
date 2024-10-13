using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // Sem přijde váš kód
        Console.WriteLine("Kolik je 2 + 4?");
       int jedna = int.Parse(Console.ReadLine());

        Console.WriteLine("Které písmeno je první v abecedě?");
        string dva = Console.ReadLine();

        Console.WriteLine("Je číslo 13 sudé (A/N)");
        string tri = Console.ReadLine();

        int skore = 0;
        if (jedna == 6) { skore = skore + 5; }
        else  skore = skore - 3;

        if (dva == "a") { skore = skore + 5; }
        else  skore = skore - 3;

        if (tri == "N") { skore = skore + 5; }
        else skore = skore - 3;

        Console.WriteLine("Vaše score je " + skore);
    }
}