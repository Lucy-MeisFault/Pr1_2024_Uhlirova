using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // Sem přijde váš kód
        Console.WriteLine("Zadej citatel");
        int cit = int.Parse(Console.ReadLine());
        Console.WriteLine("zadej jmenovatel");
        int jmen = int.Parse(Console.ReadLine());
        if (jmen != 0)
        {
            int cele = cit / jmen;
            int zbytek = cit % jmen;
            if (zbytek == 0)        
            Console.WriteLine(cit + "/" + jmen + " = " + cele);

            if (cit < jmen)
                Console.WriteLine("Zlomek " + cit + "/" + jmen + " nedokazu zjednodusit");

            if (cit % jmen != 0 && cit !> jmen)
                Console.WriteLine(cit + "/" + jmen + " = " + cele + " a " + zbytek + "/" + jmen);
        }
        else 
            Console.WriteLine(cit + "/" + jmen + " neni platny zlomek.");
    }
}