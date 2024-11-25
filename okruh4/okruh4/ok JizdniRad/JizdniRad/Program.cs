using System;

class MainClass
{

    public static void Main(string[] args)
    {
        int hours = 5;
        int minutes = 42;

        for (int i = 0; i < 20; i++)
        {
            if (minutes > 9)
            Console.WriteLine(hours + ":" + minutes);
            else Console.WriteLine(hours + ":0" + minutes);
            minutes += 13;

            if (minutes >= 60)
            {
                minutes -= 60;
                hours++;
            }

            if (hours >= 24)
            { 
            hours -= 24;
            }
        }
    }
}