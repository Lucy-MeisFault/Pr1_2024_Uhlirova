using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int passthrough = 0;
        int newNumber = 1;
        int lowNumber = int.MaxValue;

        do
        {
            do
            {
                Console.WriteLine("davej cisla pls");


            }
            while (int.TryParse(Console.ReadLine(), out newNumber) == false);

            if (newNumber > 0)
            {
                passthrough++;
                if (passthrough % 4 == 0)
                {
                    if (newNumber < lowNumber)
                        lowNumber = newNumber;
                }


            } while (newNumber > 0)




            if (passthrough < 4) Console.WriteLine("malo cisel");
            else Console.WriteLine("nejmensi cislo je " + lowNumber);
        } while (newNumber > 0);
    }
}