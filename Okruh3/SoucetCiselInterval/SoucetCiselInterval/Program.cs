using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int pruchod = 0;
        int dolnihranice = 0;
        int hornihranice = 0;
        bool ok = false;
        int soucet = 0; 

        do
        {
            Console.WriteLine("zadej spodni hranici");
        ok = int.TryParse(Console.ReadLine(), out dolnihranice);
        } while (ok = false);


        do
        {
            Console.WriteLine("zadej horni hranici");
            ok = int.TryParse(Console.ReadLine(), out hornihranice);
        } while (ok = false);

        pruchod = dolnihranice;
        while (pruchod < hornihranice)
        {
         soucet = soucet + pruchod;
         pruchod++;

        }
        Console.WriteLine("soucet cisel v intervalu je " + dolnihranice + " a " + hornihranice + " = " + soucet);
    }
}