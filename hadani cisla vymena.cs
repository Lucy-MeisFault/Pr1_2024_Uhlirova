using System.Runtime.CompilerServices;

namespace vymena
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hra();
        }
        public static int GetRNG()
        {
            Random generator = new Random();
            return generator.Next(1, 101); //generace náhodného čísla
        }
        public static int GetInput()
        {
            int input;

            do
            {
                Console.WriteLine("Zadej číslo 1-100.");
            } while ((int.TryParse(Console.ReadLine(), out input) == false || input < 1 || input > 100));
            return input; //vkládání čísel
        }
        public static string Compare(int generovane, int input)
        {
            string vysledek = "Toto je spravné číslo.";
            if (input > generovane) { vysledek = "Číslo je nižší."; };
            if (input < generovane) { vysledek = "Číslo je vyšší."; };
            return vysledek; //porovnání čísla se výsledkem
        }

        public static void Hra()
        {         
            int rng = GetRNG();
            string vysledek = "";
            int tries = 0;

            do
            {
                tries++;
                int input = GetInput();
                vysledek = Compare(rng, input);
                Console.WriteLine(vysledek);
                Console.WriteLine("======================");
            } while (vysledek != "Toto je spravné číslo."); //hlavní část
            Console.WriteLine($"Trvalo ti to {tries} pokusů.");
        }
    }
}