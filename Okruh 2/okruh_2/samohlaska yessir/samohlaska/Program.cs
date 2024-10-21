using System;

class MainClass
{
    public static void Main(string[] args)
    {

        Console.Write("Stiskni klávesu: ");
        char znak = Console.ReadKey().KeyChar;
        Console.WriteLine();

        // Sem přijde váš kód
        switch (znak)
        {
            case 'a':
                Console.WriteLine("samohlaska");
                break;
            case 'e':
                Console.WriteLine("samohlaska");
                break;
            case 'i':
                Console.WriteLine("samohlaska");
                break;
            case 'y':
                Console.WriteLine("samohlaska");
                break;
            case 'o':
                Console.WriteLine("samohlaska");
                break;
            case 'u':
                Console.WriteLine("samohlaska");
                break;
                default:
                Console.WriteLine("souhlaska");
                    break;
                
        }
        // Konec vašeho kódu

    }
}