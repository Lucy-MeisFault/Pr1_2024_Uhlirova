using System;
using System.Collections;

class MainClass
{
    public static void Main(string[] args)
    {

        int[] jizdy = {
            247,
            135,
            15,
            23,
            428,
            63,
            26,
            7
        };

        string[] ridici = {
            "Petr",
            "Pavel",
            "Jaroslav",
            "Pavel",
            "Jaroslav",
            "Petr",
            "Pavel",
            "Petr"
        };

        int prestupek = 401;

        //sem přijde váš kód

        int petrVzdalenost = 0;
        int pavelVzdalenost = 0;
        int jaroslavVzdalenost = 0;

        for (int i = 0; i < jizdy.Length; i++)
        {
            if (ridici[i] == "Petr")
                petrVzdalenost += jizdy[i];
            if (ridici[i] == "Pavel")
                pavelVzdalenost += jizdy[i];
            if (ridici[i] == "Jaroslav")
                jaroslavVzdalenost += jizdy[i];
        }

        if (prestupek <= petrVzdalenost)
            Console.WriteLine("petr zavinil nehodu");
        if (prestupek <= pavelVzdalenost)
            Console.WriteLine("pavel zavinil nehodu");
        if (prestupek <= jaroslavVzdalenost)
            Console.WriteLine("Jaroslav zavinil nehodu");
    }
}