using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> studenti = new Dictionary<string, int>();
        studenti.Add("Petr", 1);
        studenti.Add("Jana", 2);
        studenti.Add("Karel", 3);
        studenti.Add("Eva", 1);
        studenti.Add("Marek", 4);





        Console.WriteLine("Seznam studentu a znamky:");
        foreach (var v in studenti)
        {
            Console.WriteLine(v.Key + ", " + v.Value);
        }





        Console.WriteLine("Zadej jmeno studenta pro upravu znamky:");
        string jmeno = Console.ReadLine();


            if (studenti.ContainsKey(jmeno))
       {
            Console.WriteLine("Zadej novou znamku:");
            string ugh = Console.ReadLine();
            int h;



            if (int.TryParse(ugh, out h))
            {
                studenti[jmeno] = h;
                Console.WriteLine("Znamka upravena.");
            }



            else
            {
                Console.WriteLine("Neplatna znamka.");
            }
        }

        else
        {
            Console.WriteLine("Student nenalezen.");
        }





        Console.WriteLine("Aktualizovany seznam:");
        foreach (var par in studenti)
        {
            Console.WriteLine(par.Key + ", " + par.Value);
        }
    }
}
