using System;

class Program
{
    public static void Main(string[] args)
    {

        int[] sportka = new int[] { 9, 5, 6, 1, 5, 6 };

        Random generator = new Random();
        int[] zadanaCisla = new int[6];
        int penize = 0;

        for (int i = 0; i < sportka.Length; i++)
        {
            sportka[i] = generator.Next(1, 10);
            Console.WriteLine("Pozice " + (i + 1) + ": Zadejte cislo od 1 do 9");

            zadanaCisla[i] = int.Parse(Console.ReadLine());
            if (zadanaCisla[i] == sportka[i])
            {
                penize += 10;
            }
            if (zadanaCisla[i] > 9 || zadanaCisla[i] < 1)
                i--;
        }
        penize *= penize / 10;

        Console.WriteLine("Uzivatel zadal:");

        foreach (int cislo in zadanaCisla)
        {
            Console.Write(cislo + " ");
        }
        Console.WriteLine("Losovani:");
        foreach (int cislo in sportka)
        {
            Console.Write(cislo + " ");
        }

        Console.WriteLine("Uzivatel vyhral " + penize + " dolaru");
    }
}