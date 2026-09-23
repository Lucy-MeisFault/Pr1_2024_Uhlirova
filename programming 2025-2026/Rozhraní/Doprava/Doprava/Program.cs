
namespace Doprava
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Motocykl m = new Motocykl();  
            Vlak v = new Vlak();

            m.Nastartuj();
            m.Zastav();
            Console.WriteLine();
            v.Nastartuj();
            v.Zastav();


        }
    }
}
