using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int novecislo;
        int sectenecislo = 0;

        Console.WriteLine("Zadávej čísla, já je budu sčítat. Vložení 0 program ukončí.");
        
        while (true)
        {
            int.TryParse(Console.ReadLine(), out novecislo);
            
            if (novecislo == 0) break;
            sectenecislo = sectenecislo + novecislo;
        }

        Console.WriteLine("soucet je " + sectenecislo);
    }
}