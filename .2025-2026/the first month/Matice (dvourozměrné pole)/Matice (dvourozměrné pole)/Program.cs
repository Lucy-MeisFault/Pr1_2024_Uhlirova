using System;

class Program
{
    static void Main()
    {
        int[,] poland = new int[5, 5];
        Random rand = new Random();
        int smolto = int.MaxValue;
        int fatteto = int.MinValue;
        float sumto = 0;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                poland[i, j] = rand.Next(1, 51);
                Console.Write(poland[i, j] + " ");
                if (poland[i, j] < smolto)
                    smolto = poland[i, j];
                if (poland[i, j] > fatteto)
                    fatteto = poland[i, j];
                sumto = sumto + poland[i, j];
            }
            Console.WriteLine();
        }

        Console.WriteLine("small " + smolto);
        Console.WriteLine("big " + fatteto);
        Console.WriteLine("sum " + sumto);

        Console.WriteLine("diagonala:");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(poland[i, i]);
        }
    }
}