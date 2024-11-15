using System;

class MainClass
{
    public static void Main(string[] args)
    {
        //Random generator = new Random();
        //int dice = 0;
        //int passthrough = 0;
        //while (dice != 6)
        //{
        //   dice = generator.Next(1, 7);
        //    passthrough++;
        //}
        //Console.WriteLine("pocet pruchodu: " + passthrough);




        Random generator = new Random();
        int dice = 0;
        int passthrough = 0;
        while (dice != 6)
        {
            dice = generator.Next(1, 7);
            passthrough++;
        }
        Console.WriteLine("pocet pruchodu: " + passthrough);
    }
}