using System;

class MainClass
{
    public static void Main(string[] args)
    {
        Random generator = new Random();
        int metlicka = generator.Next(1, 101);
        int drvota;
        drvota = int.Parse(Console.ReadLine());
        Console.WriteLine(metlicka);
        Console.WriteLine("hadejjjjj");
        while (drvota != metlicka)
        { 
        drvota = int.Parse(Console.ReadLine());

            if (drvota > metlicka) Console.WriteLine("vic more");
            if (drvota < metlicka) Console.WriteLine("min more");
        }
        Console.WriteLine("niceeee");


    }
}