using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // sem přijde váš kód      
        Console.WriteLine("fsdfddsfsdf");
        int rokNarozeni = int.Parse(Console.ReadLine());
        int duchod = 0;
        switch (rokNarozeni)
        {
            case >= 1936 and <= 1946:
                duchod = 60; break;
            case >= 1947 and <= 1954:
                duchod = 63; break;
            default:
                Console.WriteLine("co?");
                break;
        }
    
                Console.WriteLine("Duchodovy vek je " + duchod);
        }

    }
}