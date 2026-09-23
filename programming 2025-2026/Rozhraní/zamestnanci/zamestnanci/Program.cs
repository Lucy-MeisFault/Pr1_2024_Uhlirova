namespace zamestnanci
{
    internal class Program
    {
        static void Main(string[] args)
        {


            programator p = new programator("Nick", 60000);
            ucitelka u = new ucitelka("Jeanne", 55000);

            p.Pracuj();
            Console.WriteLine();
            Console.WriteLine();
            u.Pracuj();
        }
    }
}
