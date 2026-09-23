namespace Seznam_jmen_studentů
{
    internal class Program
    {
        public static List<string> studenti = new List<string>();
        static void Main(string[] args)
        {

            studenti.Add("Eliška");
            studenti.Add("Honza");
            studenti.Add("Tereza");

            VypisStudentu();
            OdebratStudenta();
            PridatStudenta();
            SecistStudenty();
            VypisStudentu();
        }
        public static void OdebratStudenta()
        {
            Console.WriteLine("jmeno studenta ke odebrani");
            string student = Console.ReadLine();
            studenti.Remove(student);
        }
        public static void PridatStudenta()
        {
            Console.WriteLine("jmeno studenta na pridani");
            string student = Console.ReadLine();
            studenti.Add(student);
        }
        public static void SecistStudenty()
        {
            Console.WriteLine(studenti.Count + " studenti");
        }
        public static void VypisStudentu()
        {
            foreach (string student in studenti)
            {
                Console.WriteLine(student);
            }
        }
    }
}
