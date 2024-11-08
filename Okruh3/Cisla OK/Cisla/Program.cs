using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int cislo = 0; ;
        int nejvyssicislo = 0;
        int nejmensicislo = 0;
        int soucetlichych = 0;
        int soucetsudych = 0;

        Console.WriteLine("zadavej voe");
        while (true)
        {
        cislo = int.Parse(Console.ReadLine());
            if (cislo == 0) break;
            if (cislo > nejvyssicislo)
                nejvyssicislo = cislo;
            if (cislo < nejmensicislo)
                nejmensicislo = cislo;
            if (cislo % 2 != 0)
                soucetlichych = soucetlichych + cislo;
            else 
                soucetsudych = soucetsudych + cislo;
            
            }
        Console.WriteLine("nejvissi cislo: " + nejvyssicislo);
        Console.WriteLine("nejmensi cislo: " + nejmensicislo);
        Console.WriteLine("soucet lichych: " + soucetlichych);
        Console.WriteLine("soucet sudych: " + soucetsudych);
        
    }
}