using System;
using System.Diagnostics;

class MainClass
{
    public static void Main(string[] args)
    {
        // Sem přijde váš kód
        Console.WriteLine("Kolik procent získal žák z matematiky?");
        int mat = int.Parse(Console.ReadLine());
        Console.WriteLine("Kolik procent získal žák z jazyků?");
        int jaz = int.Parse(Console.ReadLine());

        if (mat < 66 && jaz < 66)
            Console.WriteLine("Doporučuje se vyučit řemeslo");
        else if (mat > jaz)
            Console.WriteLine("Doporučuje se studovat technický obor.");
        else if (mat < jaz)
            Console.WriteLine("Doporučuje se studovat humanitarny obor.");
        else
            Console.WriteLine("Vyber si sama");

    }
}