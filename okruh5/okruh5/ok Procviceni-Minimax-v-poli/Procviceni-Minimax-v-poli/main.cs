


double[] hodnoty = { 1.1, 2.35, -0.57, 4.13, -0.03, 3.14, -1.59, 2.65, -3.59 };


double min = hodnoty[0];
double max = hodnoty[0];

for (int i = 0; i < hodnoty.Length; i++)
{
    if (hodnoty[i] < min)
        min = hodnoty[i];
    if (hodnoty[i] > max) max = hodnoty[i];
}


Console.WriteLine(min);
Console.WriteLine(max);
