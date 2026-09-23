using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int[] cisla = { -6, -7, -1, 3, 0, 1, 5, 9, 8, 10 };

        int[] cisla2 = new int[10];
        int idk = 0;

        for (int i = 0; i < cisla.Length; i++)
        {
            if (i - 1 != -1)
                cisla2[i - 1] = cisla[i];
            else cisla2[9] = cisla[i];

        }

        for (int i = 0; i < cisla2.Length; i++)
            Console.Write(cisla2[i] + ", ");
    }
}