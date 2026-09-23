namespace Tiskárna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Tiskárna t = new Tiskárna();
            t.Tisk("přeji Vám hezký den.");
            Barevná_tiskárna bt = new Barevná_tiskárna();
            bt.Tisk("Už NIKDY nedám háčky ani čarky do jmen metod, tříd či proměnných.");
        }
    }
}
