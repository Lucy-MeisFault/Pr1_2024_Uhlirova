
class Program
{
    static void Main()
    {
        Random rand = new Random();
        int[] pole = new int[10];
        int small = 100;
        int beeg = 0;
        float sum = 0;

        for (int i = 0; i < pole.Length; i++)
        {
            pole[i] = rand.Next(1, 101);
            Console.Write(pole[i] + " ");
            if (pole[i] < small)
                small = pole[i];
            if (pole[i] > beeg)
                beeg = pole[i];
            sum = sum + pole[i];
        }
        Console.WriteLine();
        Console.WriteLine("small " + small);
        Console.WriteLine("big " + beeg);
        Console.WriteLine("avg " + sum / pole.Length);

        for (int i = 0; i < pole.Length - 1; i++)
        {
            for (int j = 0; j < pole.Length - i - 1; j++)
            {
                if (pole[j] > pole[j + 1])
                {
                    int temp = pole[j];
                    pole[j] = pole[j + 1];
                    pole[j + 1] = temp;
                }
            }
        }

        Console.WriteLine("Seřazené pole:");
        for (int i = 0; i < pole.Length; i++)
        {
            Console.Write(pole[i] + " ");
        }
    }
}