
namespace statistika_znamek
{
    internal class Program
    {
        public static List<int> znamky = new List<int>()
        {
         1, 2, 3, 4, 5, 4,3,3,3,1,1,1,1,1,1,1,
        };
        static void Main(string[] args)
        {
            pridatZnamku();
            PrumerZnamek();
            MaxZnamka();
            MinZnamka();
            VypsatZnamky();

        }
        public static void pridatZnamku()
        {
            Console.WriteLine("pridej znamku");
            znamky.Add(int.Parse(Console.ReadLine()));
        }
        public static void PrumerZnamek()
        {
            float sum = 0;
            
            foreach (int i in znamky)
            {
                sum += i;
            }
            Console.WriteLine("prumer: " + sum / znamky.Count);
        }
        public static void MaxZnamka()
        {
            int max = 0;
            foreach (int i in znamky)
            {
                if (i > max)
                    max = i;
            }
            Console.WriteLine("max: " + max);
        }
        public static void MinZnamka()
        {
            int min = 6;
            foreach (int i in znamky)
            {
                if (i < min)
                    min = i;
            }
            Console.WriteLine("min: " + min);
        }
        public static void VypsatZnamky()
        {
            Console.WriteLine("znamky: ");
            foreach (int i in znamky)
            {
                Console.Write(i + ", ");
            }
        }
    }
}
