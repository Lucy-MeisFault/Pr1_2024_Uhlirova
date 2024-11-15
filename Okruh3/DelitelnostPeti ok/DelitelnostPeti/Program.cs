using System;
using System.Security.Cryptography;

class MainClass
{
    public static void Main(string[] args)
    {
        int newNumber;

        do

        {

            do
            {
                Console.WriteLine("davej cisla pls");


            }
            while (int.TryParse(Console.ReadLine(), out newNumber) == false);

            if (newNumber % 5 == 0)
                Console.WriteLine(newNumber + "/" + "5" + " = " + newNumber / 5);
            else
                Console.WriteLine("not divisible by 5");
        } while (newNumber % 5 != 0);

        
    }
}