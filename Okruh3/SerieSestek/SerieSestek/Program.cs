using System;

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

        while (akthod < pocet)
        {
            hod = kostka.Next(1, 7);
            aktserie++;
        }
        if 
    }
}