namespace Hudebni_nastroje
{
    internal class Program
    {
        static void Main(string[] args)
        {
       Kytara k = new Kytara();
            Buben b = new Buben();
            k.Hraj();
            Console.WriteLine();
            Console.WriteLine();
            b.Hraj();

        }
    }
}
