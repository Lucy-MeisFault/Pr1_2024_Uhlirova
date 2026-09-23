using System;
using System.Security.Claims;

class MainClass
{
    public static void Main(string[] args)
    {

        int pocet;
        int hod;
        int akthod = 0;
        int maxserie = 0;
        int aktserie = 0;
        Random kostka = new Random();

        do
        {
            Console.WriteLine("dej cislo");
        } while (int.TryParse(Console.ReadLine(), out pocet) == false);
        Console.WriteLine("");

        while (akthod < pocet)
        {
            hod = kostka.Next(1, 7);
            Console.WriteLine(hod);
            if (hod == 6) aktserie++;
            else aktserie = 0;
            if (aktserie > maxserie) maxserie = aktserie;
            akthod++;
        }
        Console.WriteLine("");
        Console.WriteLine("");
        Console.WriteLine("Nejdelší sekvence šestek měla délku " + maxserie);
    }
}