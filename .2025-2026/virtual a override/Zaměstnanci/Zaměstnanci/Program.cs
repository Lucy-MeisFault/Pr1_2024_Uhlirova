namespace Zaměstnanci
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Zaměstnanec z = new Zaměstnanec();
            z.Pracuj();

            Učitel u = new Učitel();
            u.Pracuj();
        }
    }
}
