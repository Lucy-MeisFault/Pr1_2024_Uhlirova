using System;

class MainClass
{
    public static void Main(string[] args)
    {

        string zbozi1 = "Vejce";
        double cena1 = 3.5;

        string zbozi2 = "Rohlík";
        double cena2 = 1.9;

        string zbozi3 = "Chleba";
        double cena3 = 25;

        // Sem přijde váš kód
        Console.WriteLine("Vejce (" + cena1 + "): Kolik kusů chcete?");
        int suma1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Rohlíky (" + cena2 + "): Kolik kusů chcete?");
        int suma2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Chleba (" + cena3 + "): Kolik kusů chcete?");
        int suma3 = int.Parse(Console.ReadLine());

        double tcena = suma1 * cena1 + suma2 * cena2 + suma3 * cena3;
        Console.WriteLine("Cena = " + tcena + "Kč");
        // Konec prostoru pro kód
    }
}