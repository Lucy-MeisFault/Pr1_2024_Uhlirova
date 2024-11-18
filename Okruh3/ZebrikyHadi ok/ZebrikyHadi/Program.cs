using System;

class MainClass
{
    public static void Main(string[] args)
    {
        Random generator = new Random();

        int pozice = 1; // position
        int celkovyHody = 0; // totalThrows

        while (true)
        {
            int Hod = generator.Next(1, 7);
            celkovyHody = celkovyHody + 1;
            pozice = pozice + Hod;

            if (pozice % 11 == 0)
            {
                pozice = pozice + 10;
            }
            else if (pozice % 13 == 0)
            {
                pozice = pozice - 12;
            }

            if (pozice >= 100)
            {
                break;
            }

            Console.WriteLine("Tah " + celkovyHody + ", hod " + Hod + " a pozice " + pozice);
        }

        Console.WriteLine("Hráč vyhrál v " + celkovyHody + " tazích");
    }
}
