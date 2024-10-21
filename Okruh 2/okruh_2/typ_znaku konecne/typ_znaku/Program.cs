using System;

class MainClass
{
    public static void Main(string[] args)
    {

        Console.Write("Stiskni klávesu: ");
        char znak = Console.ReadKey().KeyChar;
        Console.WriteLine();

        // Sem přijde váš kód
        if (znak >= 48 && znak <= 57)
            Console.WriteLine("cislo");
        else if (znak < 48 || znak > 165 || (znak > 57 && znak < 65) || (znak < 97 && znak > 90) || (znak > 122 && znak < 128))
            Console.WriteLine("znak");
        else Console.WriteLine("pismeno");


        // Konec vašeho kódu

    }
}