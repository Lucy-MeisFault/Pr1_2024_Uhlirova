using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // sem přijde váš kód      
        Console.WriteLine("zadej x");
        int x = int.Parse(Console.ReadLine());

        Console.WriteLine("zadej y");
        int y = int.Parse(Console.ReadLine());

        if (x > y)
            Console.WriteLine("x vetsi");
        else if (y > x)
            Console.WriteLine("y vetsi");
        else Console.WriteLine("stejne");
    }
}