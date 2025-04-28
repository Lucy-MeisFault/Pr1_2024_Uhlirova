using System;

class MainClass
{
    public static void Main(string[] args)
    {
        // kód metody Main si jen prohlédněte ale neměňte

        Polozka[] seznam = new Polozka[3]; //nákupní seznam představuje pole se 3 položkami, zatím prázdnými

        Polozka vejce = new Polozka(); //vytvořím novou položku
        vejce.Nazev = "vejce";
        vejce.Pocet = 12;
        seznam[0] = vejce; //uložím ji do seznamu

        seznam[1] = new Polozka(); // mohu i bez dočasné proměnné
        seznam[1].Nazev = "rohlíky";
        seznam[1].Pocet = 10;

        seznam[2] = new Polozka
        {
            Nazev = "chleba",
            Pocet = 1
        };

        VypisSeznam(seznam);

        //teď je seznam naplněn. Dokážete ho vypsat?
    }

    public static void VypisSeznam(Polozka[] nakupniSeznam)
    {
        //sem přijde váš kód
    }
}