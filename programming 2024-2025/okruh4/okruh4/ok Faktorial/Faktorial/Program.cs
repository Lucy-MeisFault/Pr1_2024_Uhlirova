using System;

class MainClass
{

    public static void Main(string[] args)
    {
        int faktorial = 1;
        int n;
        Console.Write("Z jakého čísla chceš spočítat faktoriál: ");
        //dál pokračujte vy, počet členů uložte do proměnné n, faktoriál do prměnné faktorial
        do
        {
            Console.WriteLine("cisloooooooo");
        } while (int.TryParse(Console.ReadLine(), out n) == false || n <= 0);

        for (int i = 1; i <= n; i++)
        {
            faktorial *= i;
        }
        //zde končí váš kód
        Console.WriteLine($"{n}! = {faktorial}");
    }
}