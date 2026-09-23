namespace Evidence_produktů
{
    internal class Program
    {
        public static Dictionary<int, string> Evidence = new Dictionary<int, string>();
        static void Main(string[] args)
        {
            PridatProdukt();
            PridatProdukt();
            NajitPodleID();
            OdstranitProdukt();
            VypsatProdukty();
        }
        public static void PridatProdukt()
        {
            int id = int.Parse(Console.ReadLine());
            string produkt = Console.ReadLine();
            Evidence.Add(id, produkt);
        }
        public static void NajitPodleID()
        {
            int id = int.Parse(Console.ReadLine());
            string value = Evidence[id];
            Console.WriteLine(value);
        }
        public static void OdstranitProdukt()
        {
            int id = int.Parse(Console.ReadLine());
            Evidence.Remove(id);
        }
        public static void VypsatProdukty()
        {
                foreach (var item in Evidence) 
                Console.WriteLine(item);
        }
    }
}
