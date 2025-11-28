namespace Systém_vyvolávání_studentů_pomocí_fronty
{
    internal class Program
    {
        public static Queue<string> studenti = new Queue<string>();
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            studenti.Enqueue("Albert Almuzna");
            studenti.Enqueue("Berta Bulivar");
            studenti.Enqueue("Cirila Cicero");
            studenti.Enqueue(Console.ReadLine());
            studenti.Dequeue();
            Console.WriteLine(studenti.Count);
        }
        public static void PridatStudenta()
        {
             studenti.Enqueue(Console.ReadLine());
        }
        public static void VyvolatStudenta()
        {
            studenti.Dequeue();
        }
        public static void PocetStudentu()
        {
            Console.WriteLine(studenti.Count);
        }
    }
}
