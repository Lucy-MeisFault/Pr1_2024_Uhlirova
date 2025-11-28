namespace Historie_prohlížeče
{
    internal class Program
    {
        public static Stack <string> historie = new Stack<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            PridatAdresu();
            PridatAdresu();
            PridatAdresu();
            Console.WriteLine();
            Console.WriteLine(NaPredchozi());
            Console.WriteLine();
            Console.WriteLine(KdeJsem());
        }
        public static void PridatAdresu()
        {
            string adresa = Console.ReadLine();
            historie.Push(adresa);
        }
        public static string NaPredchozi()
        {
            string adresa = historie.Pop();
            return adresa;
        }
        public static string KdeJsem()
        {
            string adresa = historie.Peek();
            return adresa;
        }
    }
}
