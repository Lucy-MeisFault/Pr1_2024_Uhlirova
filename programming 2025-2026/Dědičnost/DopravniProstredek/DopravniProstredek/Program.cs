namespace DopravniProstredek
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Auto auto = new Auto();
            auto.Nazev = "fabiano";
            auto.Jizda();
            auto.ZapniMotor();
            Kolo kolo = new Kolo();
            kolo.Nazev = "Ruby";
            kolo.Jizda();
            kolo.Slapej();
        }
    }
}
