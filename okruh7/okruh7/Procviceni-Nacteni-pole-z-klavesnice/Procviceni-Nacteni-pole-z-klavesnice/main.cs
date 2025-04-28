using System;

class MainClass {
    public static void Main (string[] args) 
    {
        //do tohoto kódu nezasahujte
        int radky = 4;
        int sloupce = 3;
        int[,] tabulka = Nacti2DPole(radky, sloupce);
        Vypis2DPole(tabulka);
    }

    //sem přijde kód vaší metody


    //konec vašeho kódu

    public static void Vypis2DPole(int[,] pole)
    {
        //do kódu této metody nezasahujte
        for (int y = 0; y < pole.GetLength(0); y++)
        {
            for (int x = 0; x < pole.GetLength(1); x++)
            {
                Console.Write(pole[y, x]);
                Console.Write(" ");
            }
            Console.WriteLine();
        }
    }  
}