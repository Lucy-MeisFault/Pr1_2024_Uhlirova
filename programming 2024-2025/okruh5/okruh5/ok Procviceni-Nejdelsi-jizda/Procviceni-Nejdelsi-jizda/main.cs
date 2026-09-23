using System;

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

        int petr = 0;
        int jaroslav = 0;
        int pavel = 0;

        for (int i = 0; i < jizdy.Length; i++)
        {
            if (ridici[i] == "Petr")
                petr += jizdy[i];
            if (ridici[i] == "Pavel")
                pavel += jizdy[i];
            if (ridici[i] == "Jaroslav")
                jaroslav += jizdy[i];


        }


        if (pavel > jaroslav && pavel > petr)
            Console.WriteLine("pavel:" + pavel);
        if (pavel < jaroslav && jaroslav > petr)
            Console.WriteLine("jaroslav:" + jaroslav);
        if (pavel < petr && jaroslav < petr)
            Console.WriteLine("petr:" + petr);
    }
}