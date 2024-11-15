using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int cislo;
        int sude = 0;
        int liche = 0;

        while (true)
        {
            do
            {
                Console.WriteLine("dej cislo pls");
            } while (int.TryParse(Console.ReadLine(), out cislo) == false);

            if (cislo <= 0) break;
            else if (cislo % 2 == 0) sude++;
            else liche++;
        
        
        }
        Console.WriteLine("sude: " + sude);
        Console.WriteLine("liche: " + liche);
    }
}