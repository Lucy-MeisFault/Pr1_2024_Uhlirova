using System;

class MainClass
{

    public static void Main(string[] args)
    {
        int n;
        int cislo = 1;
        int cislo2 = 1;
        
        Console.Write("Kolik Fibonacciho čísel chceš spočítat: ");

        while (int.TryParse(Console.ReadLine(), out n) == false)
            Console.WriteLine("to neni cislo");

        for (int i = 0; i < n; i++)
        {
            if (cislo <= cislo2)
            {
                Console.WriteLine(cislo);
                cislo += cislo2;
            }
            else
            {
                Console.WriteLine(cislo2);
                cislo2 += cislo;
            }
            
        }
    }
}