using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Napis prvni slovo");
        string slovo = Console.ReadLine();

        Console.WriteLine("Napis druhe slovo");
        string slovo2 = Console.ReadLine();

        int delka = slovo.Length;
        int delka2 = slovo2.Length;

        if (delka > delka2)
            Console.WriteLine("prvni slovo je delsi");
        else if (delka < delka2)
            Console.WriteLine("druhe slovo je delsi");
        else 
            Console.WriteLine("stejne dlouhe");
    }
}