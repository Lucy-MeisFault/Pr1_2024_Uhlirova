namespace Správa_fronty_zákazníků
{
    internal class Program
    {
        public static Queue<string> zakaznici = new Queue<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            PridatZakaznika();
            pocetZakazniku();
            ObslouzitZakaznika();
            pocetZakazniku();
        }
        public static void PridatZakaznika()
        {
            string zakaznik = Console.ReadLine();
            zakaznici.Enqueue(zakaznik);
        }
        public static void pocetZakazniku()
        {
            Console.WriteLine(zakaznici.Count);
        }
        public static void ObslouzitZakaznika()
        {
            zakaznici.Dequeue();
        }
    }
}
