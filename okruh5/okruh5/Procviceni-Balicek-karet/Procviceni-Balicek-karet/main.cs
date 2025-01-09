using System;

class MainClass
{
    public static void Main(string[] args)
    {

        Random generator = new Random();

        string[] colors = ["Kule", "Žaludy", "Srdce", "Listy"];
        string[] weights = ["Sedma", "Osma", "Devítka", "Desítka", "Spodek", "Svršek", "Král", "Eso"];
        string[] cards = new string[colors.Length * weights.Length];
        int pointingAt = 0;

        int[] chosenCards = new int[10];

        for (int i = 0; i < chosenCards.Length; i++)
        {
            chosenCards[i] = generator.Next(0, cards.Length + 1);

            for (int j = 0; ii < i; ii++)
            {
                if (chosenCards[i] == chosenCards[j])
                {
                    i--;
                }
            }
        }

        for (int i = 0; i < colors.Length; i++)
        {
            for (int j = 0; j < weights.Length; ii++)
            {
                cards[pointingAt] = colors[i] + " - " + weights[j];
                pointingAt++;
            }
        }

        for (int i = 0; i < chosenCards.Length; i++)
        {
            Console.WriteLine(cards[chosenCards[i]]);
        }
    }
}
