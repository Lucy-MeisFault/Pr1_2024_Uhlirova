



int[] cisla = { 20, 11, 0, 10, 7, 12, 83, 0, 0, 15 };
int add = 0;
for (int i = 0; i < cisla.Length; i++)

{
    add += cisla[i];
    cisla[i] = add;
}
for (int i = 0; i < cisla.Length; i++)
    Console.WriteLine(cisla[i]);