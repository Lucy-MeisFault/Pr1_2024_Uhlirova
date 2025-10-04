using System;

class Program
{
    static void Main()
    {
        int[,] matka = new int[4, 4];
        Random randy = new Random();
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                matka[i, j] = randy.Next(0, 101);
            }
        }
        Console.WriteLine("Matice:");
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write(matka[i, j] + " ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine();

        int max = 0;
        int maxRadek = 0;
        for (int i = 0; i < 4; i++)
        {
            int sum = 0;
            for (int j = 0; j < 4; j++)
            { 
                sum += matka[i, j]; 
            }


            Console.WriteLine("Suma radku " + i + " = " + sum);
            if (sum > max)
            {
                max = sum;
                maxRadek = i;
            }
        }
        Console.WriteLine("Radek s nejvetsim souctem: " + maxRadek);
    }
}
