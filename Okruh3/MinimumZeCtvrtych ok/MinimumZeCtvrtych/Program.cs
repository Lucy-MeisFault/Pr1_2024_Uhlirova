using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int passthrough = 0;
        int newNumber = 1;
        int lowNumber = int.MaxValue;
        while (true)
        {
            do
            {
                Console.WriteLine("cislo pls");


            }
            while (int.TryParse(Console.ReadLine(), out newNumber) == false);

            if (newNumber <= 0) break;

            passthrough++;
            if (passthrough % 4 == 0 && newNumber < lowNumber)
                lowNumber = newNumber;
        }
        if (passthrough > 3) Console.WriteLine(lowNumber + "je nejmensi cislo");
        else Console.WriteLine("malo cisel");
    }

}