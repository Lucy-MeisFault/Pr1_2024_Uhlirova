namespace Sportovci
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Fotbalista f = new Fotbalista();
            Basketbalistka b = new Basketbalistka();

            f.Trenuj();
            Console.WriteLine();
            Console.WriteLine();
            b.Trenuj();
        }
    }
}
