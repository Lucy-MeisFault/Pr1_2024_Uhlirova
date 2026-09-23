using System;

class MainClass
{
    public static void Main(string[] args)
    {
        Random generator = new Random();
        int answer = generator.Next(1, 101);
        int cislo = 0;

        while (cislo != answer)
        {
            do
            {
                Console.WriteLine("zadej cislo");
            } while (int.TryParse(Console.ReadLine(), out cislo) == false);

            if (cislo > answer) Console.WriteLine("mensi");
            if (cislo < answer) Console.WriteLine("vetsi");
        }
        Console.WriteLine("you win!");


    }
}