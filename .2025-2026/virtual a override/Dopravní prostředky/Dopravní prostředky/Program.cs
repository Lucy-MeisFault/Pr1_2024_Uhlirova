namespace Dopravní_prostředky
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dopravní_prostředek d = new Dopravní_prostředek();
            d.Jízda();

            Auto a = new Auto();
            a.Jízda();

            Kolo k = new Kolo();
            k.Jízda();

        }
    }
}
