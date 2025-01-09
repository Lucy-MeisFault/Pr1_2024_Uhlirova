using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int[] cisla = new int[] { -11, 0, 5, -12, 13, 24, 19, 13, -17 };
        //sem přijde váš kód
        Console.WriteLine("zadej jake cislo hledas");
        int hledane = int.Parse(Console.ReadLine());
        bool existuje = false;
        for (int i = 0; i < cisla.Length; i++)
            if (cisla[i] == hledane)
            {
                Console.WriteLine(hledane + " je na pozici " + i);
                existuje = true;
            }
        if (existuje == false)
            Console.WriteLine("Číslo " + hledane + " se v poli nenachází");
    }
}