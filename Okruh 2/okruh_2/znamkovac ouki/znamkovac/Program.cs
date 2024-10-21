using System;
using System.ComponentModel.Design;

class MainClass
{
    public static void Main(string[] args)
    {
        // Sem přijde váš kód
        Console.WriteLine("Zadej procenta");
        int prc = int.Parse(Console.ReadLine());

        if (prc > 100 || prc < 0)
            Console.WriteLine("Neplatne procenta");
        else if (prc < 33)
            Console.WriteLine("Za " + prc + "% mu nalezi znamka 5");
        else if (prc < 50)
            Console.WriteLine("Za " + prc + "% mu nalezi znamka 4");
        else if (prc < 67)
            Console.WriteLine("Za " + prc + "% mu nalezi znamka 3");
        else if (prc < 83)
            Console.WriteLine("Za " + prc + "% mu nalezi znamka 2");
        else Console.WriteLine("Za " + prc + "% mu nalezi znamka 1");
    }
}