using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int n = 1000; //vyzkoušejte i jiné možnosti
        int k = 2; //vyzkoušejte i jiné možnosti


        Random random = new Random();

        int[] cookie = new int[k * 6];
        for (int i = 0; i < n; i++)
        {
            int chleba = random.Next(1, 7) + random.Next(1, 7);

            cookie[chleba - 2]++;
        }

        for (int i = 0; i < cookie.Length - 1; i++)
            Console.WriteLine(i + 2 + "..." + cookie[i] / 6 + "%");

    }
}