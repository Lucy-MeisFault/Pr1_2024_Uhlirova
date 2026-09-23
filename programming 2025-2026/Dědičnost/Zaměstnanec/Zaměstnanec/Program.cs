namespace Zaměstnanec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zamestnanec z = new Zamestnanec();
            ucitel u = new ucitel();
            programator p = new programator();
            z.Pracuj();
            u.Uc();
            p.Programuj();




        }
    }
}
