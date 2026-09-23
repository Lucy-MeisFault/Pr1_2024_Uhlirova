using System;

class MainClass
{
    public static void Main(string[] args)
    {

        int cislo = 100;
        string veta = "aaaa";

        vypis(veta, cislo);
    }

    public static void vypis(string veta, int cislo)
    {
        for (int i = 0; i < cislo; i++)
            Console.WriteLine(veta);
    }
} 