
string[] mesice = { "Leden", "Únor", "Bøezen", "Duben", "Kvìten", "Èerven", "Èervenec", "Srpen", "Záøí", "Øíjen", "Listopad", "Prosinec" };
string[] dnyVTydnu = { "Pondìlí", "Úterý", "Støeda", "Ètvrtek", "Pátek", "Sobota", "Nedìle" };
int datum = 1;
int den = 0;
for (int i = 0; i < mesice.Length; i++)
{
    for (int j = 0; j < 30; j++)
    {

        Console.Write(datum + "-" + dnyVTydnu[den] + "-" + mesice[i]);
        datum++;
        if (datum > 30) datum = 1;

        Console.WriteLine();
        den++;
        if (den == 7) den = 1;
    }
}