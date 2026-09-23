using System;

class MainClass
{
    public static void Main(string[] args)
    {

        Random generator = new Random();

        string[] colors = ["Kule", "Žaludy", "Srdce", "Listy"];
        string[] weights = ["Sedma", "Osma", "Devítka", "Desítka", "Spodek", "Svršek", "Král", "Eso"];
        string[] cards = new string[colors.Length * weights.Length];

        for (int i = 0; i < 32; i++)
        {
            if (i < 9)
                for (int j = 0; j < weights.Length; j++)
                {
                    cards[j] = weights[j] + " " + colors[0];

                }
            if (i > 8 && i < 17)
                for (int j = 0; j < weights.Length; j++)
                {
                    cards[8 + j] = weights[j] + " " + colors[1];

                }
            if (i > 16 && i < 25)
                for (int j = 0; j < weights.Length; j++)
                {
                    cards[16 + j] = weights[j] + " " + colors[2];

                }
            if (i > 24)
                for (int j = 0; j < weights.Length; j++)
                {
                    cards[24 + j] = weights[j] + " " + colors[3];

                }

        }
        for (int i = 0; i < cards.Length; i++)
        {
            Console.WriteLine(cards[i]);
        }
    }
}
