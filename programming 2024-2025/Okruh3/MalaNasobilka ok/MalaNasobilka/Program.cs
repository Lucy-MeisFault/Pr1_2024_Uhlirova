using System;

class MainClass
{
    public static void Main(string[] args)
    {
        int zaklad = 7;
        int pruchod = 1;
        int nasobek = 0;
        // zde začíná váš kód
        while (pruchod < 11)
        {
        nasobek = pruchod * zaklad;
        Console.WriteLine(zaklad + "x" + pruchod + " = " + nasobek);
        pruchod++;

        }
    }
}