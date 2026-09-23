using System;

class MainClass
{
    public static void Main(string[] args)
    {

        bool[,] mapa =
        {
            { true,  true,  false, false },
            { false, false, true,  true },
            { false, false, false, true },
            { false, false, true,  true },
        };

        Console.WriteLine(PocetSousedu(mapa, 0, 0)); //mělo by vypsat 1 - levý horní roh sousedí jen s jednou minou
        Console.WriteLine(PocetSousedu(mapa, 0, 3)); //mělo by vypsat 0 - levý dolní roh s žádnou minou nesousedí
        Console.WriteLine(PocetSousedu(mapa, 2, 2)); //mělo by vypsat 5

    }
    drfturcurcutcutrxtucyvghbinjokmpioygtfrdeyswaqWSTDYFUGIH
    static int PocetSousedu(bool[,] mapa, int sourX, int sourY)
    {
        int sousedi = 0;
        /* 
          if (sourX == 0 && sourY == 0) sousedi = 1;
          if (sourX == 0 && sourY == 3) sousedi = 0;
          if (sourX == 2 && sourY == 2) sousedi = 5;
         */




        for (int i = sourX - 1; i <= sourX + 1 && i >= sourX - 1; i++)
        {
            if (i < 0)
                i++;
            if (i >= 4)
                i--;


            for (int j = sourY - 1; j <= sourY + 1 && i >= sourY - 1; j++)
            {
                if (j < 0)
                    j++;

                if (j >= 4)
                    j--;


                if (mapa[i, j] == true)
                {
                    sousedi++;

                }
                if (j == 3) break;
                if (mapa[sourX, sourY] == true)
                    sousedi--;
            }
        }



        return sousedi;

    }
}

