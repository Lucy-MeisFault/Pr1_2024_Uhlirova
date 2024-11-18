using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int nejcislo = 0;
            int cislo;
        while (true)
        {
            do
            {
                Console.WriteLine("zadej cislo plis");
            }
            while (int.TryParse(Console.ReadLine(), out cislo) == false);
            
            if (cislo <= 0 ) break;
            if (cislo > nejcislo) nejcislo = cislo;
        }

        if (nejcislo <= 0) Console.WriteLine("zadne cislo");
        else Console.WriteLine("nejvetsi cislo je " + nejcislo);
    }
}