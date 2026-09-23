using System;

class MainClass
{
    public static void Main(string[] args)
    {
    int hornihranice;
    int dolnihranice;
    int soucet = 0;
        do
        {
            Console.WriteLine("zadej dolni hranici");
        } while (int.TryParse(Console.ReadLine(), out dolnihranice) == false);
        
        do
        {
            Console.WriteLine("zadej horni hranici");
        } while (int.TryParse(Console.ReadLine(), out hornihranice) == false);


        while (true)
        {
         soucet = dolnihranice + soucet;
            dolnihranice++;
            if (dolnihranice > hornihranice ) break;
        }
        Console.WriteLine(soucet);
    }
}