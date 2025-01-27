using System;

class MainClass
{
    public static void Main(string[] args)
    {
        double cislo1 = 1.3;
        double cislo2 = 4.6;
        double cislo3 = -3.3;
        double Maximum = MainClass.Maximum(cislo1, cislo2, cislo3);
        Console.WriteLine($"Největší ze zadaných čísel je {Maximum}.");
    }

    //sem napište deklaraci metody
    public static double Maximum(double cislo1, double cislo2, double cislo3)
    {
        if (cislo1 >= cislo2 && cislo1 >= cislo3)
            return cislo1;
        else if (cislo2 >= cislo1 && cislo2 >= cislo3)
            return cislo2;
        else
            return cislo3;
    }
}