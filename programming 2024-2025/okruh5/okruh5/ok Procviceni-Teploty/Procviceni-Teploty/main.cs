using System;

class MainClass
{
    public static void Main(string[] args)
    {
        double[] teploty = { 13.7, 14.2, 14.3, 14.8, 15.2, 16.0, 16.3, 17.1 };
        Console.WriteLine(" čas  | teplota ");
        int hodiny = 5;
        int minuty = 30;
        for (int i = 0; i < teploty.Length; i++)
        {
            if (minuty == 0)
                Console.WriteLine("0" + hodiny + ":" + minuty + "0 | " + teploty[i] + "°C");
            else
                Console.WriteLine("0" + hodiny + ":" + minuty + " | " + teploty[i] + "°C");

            minuty += 30;
            if (minuty >= 60)
            {
                minuty = 0;
                hodiny++;
            }


        }


    }
}