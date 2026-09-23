namespace navigace
{
    internal class Program
    {
        public static Stack<string> predchozi = new Stack<string>();
        public static Stack<string> nasledujici = new Stack<string>();
        public static string nyni = "hxxp://somethingidkanymore";
        static void Main(string[] args)
        {

            predchozi.Push("hxxp://example[dot]com");
            predchozi.Push("hxxps://wikipedia[dot]org");
            predchozi.Push("hxxps://github[dot]com");
            nasledujici.Push("hxxps://stackoverflow[dot]com");
            nasledujici.Push("hxxps://mozilla[dot]org");
            zpet();
            dopredu();
            aktualni();
            novaStranka();

        }
        public static void zpet()
        {
            
            nasledujici.Push(nyni);
            nyni = predchozi.Pop();
        }
        public static void dopredu()
        {
            predchozi.Push(nyni);
            nyni = nasledujici.Pop();
        }
        public static void aktualni()
        {
            Console.WriteLine(nyni);
        }
        public static void novaStranka()
        {
            predchozi.Push(nyni);
            nyni = "nova stranka";
            while (nasledujici.Count > 0)
            {
                nasledujici.Pop();
            }

        }
    }
}
