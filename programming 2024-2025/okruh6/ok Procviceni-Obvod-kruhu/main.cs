using System;

class MainClass
{
    //tuto metodu neměňte
    public static void Main(string[] args)
    {
        double polomer = 3;
        Console.WriteLine($"Obvod kruhu o poloměru {polomer} je {Obvod(polomer)}");
        polomer = 1.5;
        Console.WriteLine($"Obvod kruhu o poloměru {polomer} je {Obvod(polomer)}");
    }


    public static double Obvod(double polomer)
    {
        double vysledek;
        vysledek = 2 * 3.14 * polomer;
        return vysledek;
    }
    //Sem přijde váš kód
}