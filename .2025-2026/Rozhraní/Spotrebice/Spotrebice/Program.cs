namespace Spotrebice
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Pracka p = new Pracka();
            Lednice l = new Lednice();
            p.ZapojDoSite();
            p.OdpojOdSite();

            Console.WriteLine();
            Console.WriteLine();

            l.ZapojDoSite();
            l.OdpojOdSite();
        }
    }
}
