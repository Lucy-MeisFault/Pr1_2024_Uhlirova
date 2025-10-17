





using Auto_a_Autopark;

class Program
{
    static void Main()
    {
        //dummy data 
        Autopark p = new Autopark();
        p.PridejAuto(new Auto { Znacka = "Skoda", Model = "Octavia", RokVyroby = 2015, NajeteKilometry = 120000 });
        p.PridejAuto(new Auto { Znacka = "Toyota", Model = "Corolla", RokVyroby = 2018, NajeteKilometry = 90000 });
        p.PridejAuto(new Auto { Znacka = "Ford", Model = "Focus", RokVyroby = 2012, NajeteKilometry = 180000 });

        Console.WriteLine("Pridani nového auta");
        Console.WriteLine("Znacka:");
        string z = Console.ReadLine();
        Console.WriteLine("Model:");
        string m = Console.ReadLine();
        Console.WriteLine("Rok vyroby:");
        int r = int.Parse(Console.ReadLine());
        Console.WriteLine("Najete kilometry:");
        int k = int.Parse(Console.ReadLine());
        p.PridejAuto(new Auto { Znacka = z, Model = m, RokVyroby = r, NajeteKilometry = k });


        p.Vypis();



        Console.WriteLine("Zadej znacku auta k odstraneni:");
        string aaa = Console.ReadLine();
        Console.WriteLine("Zadej model auta");
        string bbb = Console.ReadLine();

        p.OdeberAuto(aaa, bbb);

        Console.WriteLine("Konecny seznam:");
        p.Vypis();
    }
}
