


int[] hodnoty = { -20, 11, 0, 10, -7, 12, -83, 0, 0, 15 };
int zapor = 0;
int kladne = 0;
for (int i = 0; i < hodnoty.Length; i++)
{
    if (hodnoty[i] < 0)
        zapor++;
    else kladne++;
}
if (kladne > zapor)
    Console.WriteLine("kladnych je vic");
if (kladne < zapor)
    Console.WriteLine("zapornych je vic");
if (kladne == zapor)
    Console.WriteLine("stejne");


