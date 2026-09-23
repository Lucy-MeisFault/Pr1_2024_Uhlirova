using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int vyska = 10;
        vyska += 1;
        for (int i = 0; i < vyska; i++)
        {



            for (int j = 0; j < i; j++)
            {
                if (j == 0)
                {
                    for (int k = 0; k < vyska - i; k++)
                    {
                        Console.Write(" ");
                    }
                }


                Console.Write("[]");
            }
            Console.WriteLine(" ");
          
        }
    }
}