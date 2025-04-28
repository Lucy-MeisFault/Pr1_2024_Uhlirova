using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // zde vytvořte proměnnou typu 2D pole řetězců o rozměrech 5 x 5 prvků
        string[,] diagonaly = new string[5, 5];
        for (int i = 0; i < diagonaly.GetLength(0); i++)
            for (int j = 0; j < diagonaly.GetLength(1); j++)
            {
                diagonaly[i, j] = "  ";
                if (j == i) diagonaly[i, j] = "#";
                if (j + i == diagonaly.GetLength(0)) diagonaly[i, j] = "#";

            }
        // promennou nazvete diagonaly
        // uložt do všechn prvků pole mezery, jen do diagonál vložte #
        // je mnoho způsobů, jak to provést, vyberte si ten svůj


        //zde pole vypíšeme - vypisovací metoda už je připravena
        Vypis2DPole(diagonaly);

    }
    public static void Vypis2DPole(string[,] pole)
    {
        for (int y = 0; y < pole.GetLength(0); y++)
        {
            for (int x = 0; x < pole.GetLength(1); x++)
            {
                Console.Write(pole[y, x]);
            }
            Console.WriteLine();
        }
    }
}