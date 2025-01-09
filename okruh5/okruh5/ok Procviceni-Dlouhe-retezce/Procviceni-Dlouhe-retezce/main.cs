
string[] strings = new string[5];
Console.WriteLine("zadej 5 retezcu...");
for (int i = 0; i < 5; i++)
    strings[i] = Console.ReadLine();


for (int i = 0; i < strings.Length; i++)
{
    if (strings[i].Length > 5)
        Console.WriteLine(strings[i]);
}