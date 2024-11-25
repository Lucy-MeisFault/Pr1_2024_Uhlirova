using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int polomer = 25;
        polomer = polomer *2;
        //dál pokračujte vy

        for (int i = 0; i < polomer; i++)
        {



            for (int j = 0; j < i; j++)
            {
                if (j == 0)
                {
                    for (int k = 0; k < polomer - i; k++)
                    {
                        Console.Write(" ");
                    }
                }


                Console.Write("[]");
            }
            Console.Write("\n");
        }


    }
}
