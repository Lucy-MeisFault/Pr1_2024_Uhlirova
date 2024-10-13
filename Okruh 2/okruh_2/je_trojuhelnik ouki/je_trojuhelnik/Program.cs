using System;

class MainClass
{
    public static void Main(string[] args)
    {

        string nacteno;

        Console.Write("Zadej stranu A: ");
        nacteno = Console.ReadLine();
        double a = double.Parse(nacteno);

        Console.Write("Zadej stranu B: ");
        nacteno = Console.ReadLine();
        double b = double.Parse(nacteno);

        Console.Write("Zadej stranu C: ");
        nacteno = Console.ReadLine();
        double c = double.Parse(nacteno);

        bool lzeSestavit;

        if ((a + b) > c || (a + c) > b || (c + b) > a)
        {
        lzeSestavit = true;
        }
        if (lzeSestavit = true)
        {
            Console.WriteLine("Trojuhelik lze sestavit");
        }
      

    }
}