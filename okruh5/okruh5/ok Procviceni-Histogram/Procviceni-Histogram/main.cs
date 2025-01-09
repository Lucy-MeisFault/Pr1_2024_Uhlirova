using System;
using System.Xml;

class MainClass
{
    public static void Main(string[] args)
    {
        int[] hodnoty = { 1, 3, 2, 4, 7, 12, 4 };

        //zde pokračujte
        for (int i = 0; i < hodnoty.Length; i++)
        {
            Console.Write(i + ": ");
            for (int j = 0; j < hodnoty[i]; j++)
            {

                Console.Write("#");
            }
            Console.WriteLine(" ");
        }

    }
}