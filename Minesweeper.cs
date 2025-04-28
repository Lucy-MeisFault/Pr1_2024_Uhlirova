using System;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

class MainClass
{
    public static void Main(string[] args)
    {
        int[,] polee = pole();
        do
        {
            Interakce(polee);
            write(polee);
        } while (Vyhra(polee));
        Console.WriteLine("Vyhráli jste!!!");
    }
    public static int[,] pole()
    {
        /* 
        aby se použilo co nejméně polí, tak máme vlastní system v intech.
        9 je mina, 99 je prázdné
        záporné číslo je políčko, které hráč již odhalil
         */

        int[,] pole = new int[8, 8];
        Random random = new Random();
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                int randomizer = random.Next(1, 10);
                if (randomizer == 3)
                    pole[i, j] = 9; // 9 je mina
                else pole[i, j] = 99; //99 je bezpečí 

            }

        }
        return pole;
    }
    public static int[,] write(int[,] check)
    {
        Console.Clear();
        int y = 1;
        for (int i = 0; i < 8; i++)
        {


            for (int j = 0; j < 8; j++)
            {
                if (check[i, j] > 0)
                    Console.Write("[ ]");
                else if (check[i, j] == -9)
                {
                    Console.Write("[X]");
                    Thread.Sleep(3000);
                }
                else Console.Write("[" + sousede(check, i, j) + "]");

            }
            Console.WriteLine(" (" + y + ")");
            y++;
        }
        Console.WriteLine("(1)(2)(3)(4)(5)(6)(7)(8)");
        return check;
    }
    public static int[,] Interakce(int[,] pole) //interakce s hráčem
    {
        Console.WriteLine("vyberte souřadnici Y");
        int X = int.Parse(Console.ReadLine()); //dont even ask
        Console.WriteLine("vyberte souřadnici X");
        int Y = int.Parse(Console.ReadLine());

        pole[X - 1, Y - 1] = pole[X - 1, Y - 1] * -1; //-1 aby interakce byla "lidská"
        if (pole[X - 1, Y - 1] == -9)
            Crash();
        if (pole[X - 1, Y - 1] == -99)
            Freespace(pole, (X - 1), (Y - 1));
        return pole;
    }

    public static int sousede(int[,] matice, int i, int j) //hledá sousední miny
    {
        int sousedi = 0;

        if ((i - 1 >= 0) && (j - 1 >= 0))
            if (matice[i - 1, j - 1] == 9)
                sousedi++;
        if ((i - 1 >= 0) && j >= 0)
            if (matice[i - 1, j] == 9)
                sousedi++;
        if ((i - 1 >= 0) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i - 1, j + 1] == 9)
                sousedi++;
        if ((i >= 0) && (j - 1 >= 0))
            if (matice[i, j - 1] == 9)
                sousedi++;
        if ((i >= 0) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i, j + 1] == 9)
                sousedi++;
        if ((i + 1 <= matice.GetLength(0) - 1) && (j - 1 >= 0))
            if (matice[i + 1, j - 1] == 9)
                sousedi++;
        if ((i + 1 <= matice.GetLength(0) - 1) && (j >= 0))
            if (matice[i + 1, j] == 9)
                sousedi++;
        if ((i + 1 <= matice.GetLength(0) - 1) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i + 1, j + 1] == 9)
                sousedi++;

        return sousedi;
    }
    static void Crash()
    {
        for (int t = 5; t > -1; t--)
        {
            Console.Clear();
            Console.WriteLine($"Crashing in {t}...");
            Thread.Sleep(1000);
        }

        int i = 0;
        int j = 0;
        i = j / i; //prohráli jste
    }
    public static int[,] Freespace(int[,] matice, int i, int j) //ma odhalit vsechny sousedni volna mista, nefunguje na 100% ale bez toho se to hrat neda
    {
        if ((i - 1 >= 0) && (j - 1 >= 0))
            if (matice[i - 1, j - 1] == 99)
                if (sousede(matice, i - 1, j - 1) == 0)
                {
                    matice[i - 1, j - 1] *= -1;
                    Freespace(matice, i - 1, j - 1);
                }
                else matice[i - 1, j - 1] *= -1;

        if ((i - 1 >= 0) && j >= 0)
            if (matice[i - 1, j] == 99)
                if (sousede(matice, i - 1, j) == 0)
                {
                    matice[i - 1, j] *= -1;
                    Freespace(matice, i - 1, j);
                }
                else matice[i - 1, j] *= -1;

        if ((i - 1 >= 0) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i - 1, j + 1] == 99)
                if (sousede(matice, i - 1, j + 1) == 0)
                {
                    matice[i - 1, j + 1] *= -1;
                    Freespace(matice, i - 1, j + 1);
                }
                else matice[i - 1, j + 1] *= -1;

        if ((i >= 0) && (j - 1 >= 0))
            if (matice[i, j - 1] == 99)
                if (sousede(matice, i, j - 1) == 0)
                {
                    matice[i, j - 1] *= -1;
                    Freespace(matice, i, j - 1);
                }
                else matice[i, j - 1] *= -1;

        if ((i >= 0) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i, j + 1] == 99)
                if (sousede(matice, i, j + 1) == 0)
                {
                    matice[i, j + 1] *= -1;
                    Freespace(matice, i, j + 1);
                }
                else matice[i, j + 1] *= -1;

        if ((i + 1 <= matice.GetLength(0) - 1) && (j - 1 >= 0))
            if (matice[i + 1, j - 1] == 99)
                if (sousede(matice, i + 1, j - 1) == 0)
                {
                    matice[i + 1, j - 1] *= -1;
                    Freespace(matice, i + 1, j - 1);
                }
                else matice[i + 1, j - 1] *= -1;

        if ((i + 1 <= matice.GetLength(0) - 1) && (j >= 0))
            if (matice[i + 1, j] == 99)
                if (sousede(matice, i + 1, j) == 0)
                {
                    matice[i + 1, j] *= -1;
                    Freespace(matice, i + 1, j);
                }
                else matice[i + 1, j] *= -1;

        if ((i + 1 <= matice.GetLength(0) - 1) && (j + 1 <= matice.GetLength(1) - 1))
            if (matice[i + 1, j + 1] == 99)
                if (sousede(matice, i + 1, j + 1) == 0)
                {
                    matice[i + 1, j + 1] *= -1;
                    Freespace(matice, i + 1, j + 1);
                }
                else matice[i + 1, j + 1] *= -1;

        return matice;
    }



    public static bool Vyhra(int[,] pole)
    {
        int pocet = 0; //secte pocet volnych mist
        int soucet = 0; //pocet odhalenych volnych mist
        
        bool vyhra = true;
        for (int i = 0; i < 8; i++)
        {


            for (int j = 0; j < 8; j++)
            {
                if (pole[i, j] == 99 || pole[i, j] == -99)
                    pocet++;
                if (pole[i,j] == -99)
                    soucet++;
            }
        }
        if (soucet == pocet) 
            vyhra = false;
                return vyhra;
    }
}