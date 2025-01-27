using System;

class MainClass
{
    //tuto mětodu neměňte
    public static void Main(string[] args)
    {
        Console.WriteLine(JeVNorme(35.1, 33, 3.5)); //true
        Console.WriteLine(JeVNorme(35.1, 33, 1.5)); //false
        Console.WriteLine(JeVNorme(11.8, 13, 1.3)); //true
    }

    //zde napište vaši metoduA
    public static bool JeVNorme(double real, double shouldBe, double tolerance)
    {
        bool re = true;
        if (shouldBe - real <= tolerance && real - shouldBe >= tolerance)
            re = false;
        return re;
    }
}