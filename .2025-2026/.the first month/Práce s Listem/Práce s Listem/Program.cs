using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Random rand = new Random();
        List<int> list = new List<int>();

        for (int i = 0; i < 20; i++)
        {
            list.Add(rand.Next(1, 101));
        }

        Console.WriteLine("Původní list:");
        foreach (int item in list)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        list.Add(rand.Next(1, 101));

        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] % 2 == 0)
            {
                list.RemoveAt(i);
            }
        }

        Console.WriteLine("Finální list:");
        foreach (int item in list)
        {
            Console.Write(item + " ");
        }
    }
}