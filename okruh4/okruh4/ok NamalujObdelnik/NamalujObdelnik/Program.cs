using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int vyska = 10;
        int sirka = 6;
        //dál pokračujte vy
        for (int i = 0; i < vyska; i++) 
        {
        for (int j = 0; j < sirka; j++)
                Console.Write("[]");
            Console.WriteLine(" ");
        }
    }
}