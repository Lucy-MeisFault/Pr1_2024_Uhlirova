

Random random = new Random();

int[] cookie = new int[6];
for (int i = 0; i < 600; i++)
{
    int chleba = random.Next(1, 7);

    cookie[chleba - 1]++;
}

for (int i = 0; i < cookie.Length; i++)
    Console.WriteLine(cookie[i] / 6 + "%");