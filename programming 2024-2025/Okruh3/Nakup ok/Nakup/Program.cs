using System;

class MainClass
{
    public static void Main(string[] args)
    {
        List<double> availableItems = new List<double> { 3.5, 5.5, 10 };

        // float rohlik = 3.5;
        // float houska = 5.5;
        // float chleba = 10;

        int itemsCount = 0;
        double cost = 0;

        while (itemsCount < 10)
        {
            Console.WriteLine($"Chcete rohlik ({availableItems[0]}Kc), housku ({availableItems[1]}Kc) ci chleba ({availableItems[2]}Kc)?");
            int input = Convert.ToInt32(Console.ReadLine());

            if (input == 0)
            {
                break;
            }

            itemsCount++;

            cost += availableItems[input - 1];

            if (itemsCount == 10)
            {
                break;
            }


        }

        Console.WriteLine($"Pocet zakoupenych polozek je {itemsCount}, cena {cost}Kc");




    }
}
