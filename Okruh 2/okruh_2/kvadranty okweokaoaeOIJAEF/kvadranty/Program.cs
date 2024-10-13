using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // Sem přijde váš kód
        Console.WriteLine("zadej x");
        int x = int.Parse(Console.ReadLine());
        Console.WriteLine("zadej y");
        int y = int.Parse(Console.ReadLine());

        if (x > 0 && y > 0) { Console.WriteLine("1"); }
        if (x > 0 && y < 0) { Console.WriteLine("4"); }
        if (x < 0 && y > 0) { Console.WriteLine("2"); }
        if (x < 0 && y < 0) { Console.WriteLine("3"); }
        if (x == 0 || y == 0) { Console.WriteLine("na ose"); }
        // Konec vašeho kódu
    }
}