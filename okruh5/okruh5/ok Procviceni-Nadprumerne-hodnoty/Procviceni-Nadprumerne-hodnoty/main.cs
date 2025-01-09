

double soucetProPrumer = 0;

double[] cisla = new double[6];

Console.WriteLine("Zadejte 6 èísel:");

for (int i = 0; i < cisla.Length; i++)
{
    Console.Write("Zadejte èíslo:");
    cisla[i] = int.Parse(Console.ReadLine());
}

for (int i = 0; i < cisla.Length; i++)
{ soucetProPrumer = soucetProPrumer + cisla[i]; }

soucetProPrumer = soucetProPrumer / 6;

for (int i = 0; i < cisla.Length; i++)
{
    if (cisla[i] > soucetProPrumer)
        Console.WriteLine(cisla[i]);
}
