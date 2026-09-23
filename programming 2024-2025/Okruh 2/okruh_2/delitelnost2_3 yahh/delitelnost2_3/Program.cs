namespace delitelnost23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Číslo pls");
            int a = int.Parse(Console.ReadLine());
            bool d = a % 2 == 0;
            bool t = a % 3 == 0;

            if (d && t) { Console.WriteLine("Je dělitelný 2 i 3"); }

            if (d && !t) { Console.WriteLine("Je dělitelný 2"); }

            if (t && !d) { Console.WriteLine("Je dělitelný 3"); }

            if (!t && !d) { Console.WriteLine("Není dělitenlé ani 2, ani 3"); }
        }
    }
}
