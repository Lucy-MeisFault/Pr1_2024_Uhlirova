namespace knp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string AAAAAA;
            while (true) {
                while (true)
                {
                    string playersWeapon = "kbDLHgbhjblDGBHKLgbkhlg";
                    while (true)
                    {
                        Console.WriteLine("rock, paper or scissors?");
                        playersWeapon = Console.ReadLine();
                        playersWeapon = playersWeapon.ToLower();
                        Console.WriteLine("");

                        if (playersWeapon == "rock" || playersWeapon == "paper" || playersWeapon == "scissors") break;
                    }



                    Random generator = new Random();
                    int cislo = generator.Next(1, 4);
                    string enemyWeapon = "placeholder";
                    switch (cislo)
                    {
                        case 1: enemyWeapon = "rock"; break;
                        case 2: enemyWeapon = "paper"; break;
                        case 3: enemyWeapon = "scissors"; break;
                    }

                    Console.WriteLine("Player chose " + playersWeapon);
                    Console.WriteLine("Opponent chose " + enemyWeapon);
                    Console.WriteLine("");




                    if (enemyWeapon == playersWeapon)
                        Console.WriteLine("draw");
                    else if ((enemyWeapon == "scissors" || playersWeapon == "scissors") && (enemyWeapon == "rock" || playersWeapon == "rock"))
                        Console.WriteLine("rock wins");
                    else if ((enemyWeapon == "rock" || playersWeapon == "rock") && (enemyWeapon == "paper" || playersWeapon == "paper"))
                        Console.WriteLine("paper wins");
                    else
                        Console.WriteLine("scissors win");

                    if (enemyWeapon != playersWeapon) break;
                }
                Console.WriteLine("would you lie to play again? y/n");
                AAAAAA = Console.ReadLine();
                if (AAAAAA == "n") break;
            }
        }
    }
}
