
class Program
{
    static void Main()
    {
        Console.WriteLine("Zadej slovo:");
        string slovo = Console.ReadLine();

        Dictionary<char, int> pocet = new Dictionary<char, int>();
        // i didnt even know they could do that that's so cool this basically makes a key for each letter and then it just adds to the value this is cool
        foreach (char pismeno in slovo)
        {
            if (pocet.ContainsKey(pismeno))
            {
                pocet[pismeno]++;
            }
            else
            {
                pocet.Add(pismeno, 1);
            }
        }
        Console.WriteLine("Vyskyt pismen:");
        foreach (var v in pocet)
        {
            Console.WriteLine(v.Key + ", " + v.Value);
        }
    }
}
