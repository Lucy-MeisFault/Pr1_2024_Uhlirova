using System;

class MainClass
{
    public static void Main(string[] args)
    {

        int[] cisla = { 1, -5, 0, 4, 0, 7, 12, 0, 4 };

        int[] cisla2 = new int[9];
        int chleba = 0;

        for (int i = 0; i < cisla.Length; i++)
        {
            if (cisla[i] != 0)
            {
                cisla2[i - chleba] = cisla[i];
            }
            else
            {
                chleba++;

            }


        }




        Console.WriteLine(String.Join(", ", cisla2));
    }
}