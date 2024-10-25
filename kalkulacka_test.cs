namespace calc_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vítej v kalkulačce s náhodnými čísly!");
            Console.WriteLine("Chceš zadat čísla ručně nebo použít náhodná čísla? (1 = ruční, 2 = náhodná)");
            int rozhodnuti = int.Parse(Console.ReadLine());

            float cislo1;
            float cislo2;
            string operace = "";
            float vysledek;

            if (rozhodnuti == 1)
            {
                Console.WriteLine("Zadej cislo 1");
                cislo1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Zadej cislo 2");
                cislo2 = int.Parse(Console.ReadLine());
            }
            else
            {
                Random generator = new Random();
                cislo1 = generator.Next(1, 101);
                cislo2 = generator.Next(1 , 101);
            }

            Console.WriteLine("Vyber operaci: +, -, *, /");
            operace = Console.ReadLine();

            if (operace == "/" && cislo2 == 0)
                Console.WriteLine("nulou nelze delit.");
            else
            {
                if (operace == "+")
                {
                    vysledek = cislo1 + cislo2;
                    Console.WriteLine(cislo1 + " + " + cislo2 + " = " + vysledek);
                }
                else if (operace == "-")
                {
                    vysledek = cislo1 - cislo2;
                    Console.WriteLine(cislo1 + " - " + cislo2 + " = " + vysledek);
                }
                else if (operace == "*")
                {
                    vysledek = cislo1 * cislo2;
                    Console.WriteLine(cislo1 + " * " + cislo2 + " = " + vysledek);
                }
                else if (operace == "/")
                {
                    vysledek = cislo1 / cislo2;
                    Console.WriteLine(cislo1 + " / " + cislo2 + " = " + vysledek);
                }
                else
                    Console.WriteLine("neplatna operace.");
            }
        }
    }
}
