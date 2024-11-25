using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int strana = 10;
        int nic = 0;
        int hrana = 10;

        for (int i = 0; i < strana; i++) 
        {
            for (int k = 0; k < nic; k++) { Console.Write("  "); }

            for (int j = 0; j < hrana; j++)
            {
                
                Console.Write("[]");

            }
            Console.WriteLine(""); 
         nic ++; 
            hrana--;
        }
    }
}