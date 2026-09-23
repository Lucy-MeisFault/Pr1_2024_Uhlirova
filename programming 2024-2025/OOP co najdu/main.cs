using System;

class MainClass {
    public static void Main (string[] args) {
        string[] pieces =
        {
            "♙ ", "♖ ", "♘ ", "♗ ", "♕ ", "♔ ",
            "♟ ", "♜ ", "♞ ", "♝ ", "♛ ", "♚ ",
            "  "
        };

        int[,] chessboard =
        {
            { 7, 8, 9, 10, 11, 9, 8, 7 },
            { 6, 6, 6, 6, 6, 6, 6, 6 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 12, 12, 12, 12, 12, 12, 12, 12 },
            { 0, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 2, 3, 4, 5, 3, 2, 1 }
        };

        char[] alphabet = new char[]
        {
            'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h'
        };

        string[] players = {"White", "Black"};

        bool player = false;

        while (true)
        {
            PrintChessboard(pieces, chessboard, alphabet, players, player);
            GetInput(pieces, chessboard, alphabet, player);

            player = !player;
        }
    }

    public static void PrintChessboard(string[] pieces, int[,] chessboard, char[] alphabet, string[] players, bool player)
    {
        Console.Clear();

        Console.WriteLine($"{players[Convert.ToInt32(player)]}'s turn!\n");

        bool colorSwitch = true;
        for (int i = 0; i < chessboard.GetLength(1); i++)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.Write(chessboard.GetLength(1) - i);
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write("  ");
            for (int j = 0; j < chessboard.GetLength(0); j++)
            {
                if (colorSwitch)
                {
                    Console.BackgroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                }
                Console.Write(pieces[chessboard[i, j]]);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Black;
                colorSwitch = !colorSwitch;
            }
            Console.WriteLine();
            colorSwitch = !colorSwitch;
        }
        Console.Write("\n   ");
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        for (int i = 0; i < chessboard.GetLength(0); i++)
        {
            Console.Write(alphabet[i] + " ");
        }
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void GetInput(string[] pieces, int[,] chessboard, char[] alphabet, bool player)
    {
        Console.Write("\n\n");
        Hell:
        Console.Write("Select a piece (example 'a1'): ");
        string input = Console.ReadLine();

        (int, int) position1 = (0, 0);
        char[] chars1 = input.ToCharArray();
        position1.Item1 = chessboard.GetLength(1) - (chars1[1] - '0'); // JavaScript ahh
        position1.Item2 = Array.IndexOf(alphabet, char.ToLower(chars1[0]));

        if (chessboard[position1.Item1, position1.Item2] == 12 || chessboard[position1.Item1, position1.Item2] / 6 != Convert.ToInt32(player))
        {
            Console.WriteLine("Can't do that!\n");
            goto Hell;
        }

        Console.Write("Select a place to go (example 'a1'): ");
        input = Console.ReadLine();

        (int, int) position2 = (0, 0);
        char[] chars2 = input.ToCharArray();
        position2.Item1 = chessboard.GetLength(1) - (chars2[1] - '0');
        position2.Item2 = Array.IndexOf(alphabet, char.ToLower(chars2[0]));

        if (chessboard[position2.Item1, position2.Item2] == 12)
        {
            int swap = chessboard[position2.Item1, position2.Item2];
            chessboard[position2.Item1, position2.Item2] = chessboard[position1.Item1, position1.Item2];
            chessboard[position1.Item1, position1.Item2] = swap;
        }
        else if (chessboard[position2.Item1, position2.Item2] / 6 == Convert.ToInt32(!player))
        {
            chessboard[position2.Item1, position2.Item2] = chessboard[position1.Item1, position1.Item2];
            chessboard[position1.Item1, position1.Item2] = 12;
        }
        else
        {
            Console.WriteLine("Can't do that!\n");
            goto Hell;
        }
    }
}



