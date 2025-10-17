
{
    static void Main()
    {
        int[] pole = VytvorPole(10);
        VypisPole(pole);
        Console.WriteLine("min " + NajdiMinimum(pole));
        Console.WriteLine("max " + NajdiMaximum(pole));
        Console.WriteLine("prumer " + VypocitejPrumer(pole));
    }

    static int[] VytvorPole(int velikost)
    {
        Random random = new Random();
        int[] pole = new int[velikost];
        for (int i = 0; i < pole.Length; i++)
        {
            pole[i] = random.Next(1, 101);
        }
        return pole;
    }

    static void VypisPole(int[] pole)
    {
        foreach (int i in pole)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine();
    }

    static int NajdiMinimum(int[] pole)
    {
        int min = int.MaxValue;
        for (int i = 0; i < pole.Length; i++)
        {
            if (pole[i] < min)
            {
                min = pole[i];
            }
        }
        return min;
    }

    static int NajdiMaximum(int[] pole)
    {
        int max = int.MinValue;
        for (int i = 0; i < pole.Length; i++)
        {
            if (pole[i] > max)
            {
                max = pole[i];
            }
        }
        return max;
    }

    static float VypocitejPrumer(int[] pole)
    {
        float sum = 0;
        for (int i = 0; i < pole.Length; i++)
        {
            sum = sum + pole[i];
        }
        return sum / pole.Length;
    }
}