using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Text.Json;

namespace serializace
{



    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Serializace & Deserializace – hotové řešení");

            var studenti = new List<Student>
            {
                new Student("Anna", "Nováková", new List<int>{ 1, 2, 1, 3 }),
                new Student("Petr", "Svoboda", new List<int>{ 2, 2, 3, 1 }),
                new Student("Lucie", "Králová", new List<int>{ 1, 1, 1, 1 }),
                new Student("Jan", "Dvořák", new List<int>{ 3, 4, 2 }),
                new Student("Eva", "Malá", new List<int>{ 1, 2, 2, 2, 3 })
            };

            var trida = new Trida("2.B", studenti);

            SerializujXML(trida, "trida.xml");
            SerializujJSON(trida, "trida.json");

            var tridaXml = NactiXML("trida.xml");
            var tridaJson = NactiJSON("trida.json");

            VypisTridu(tridaXml);

            VypisTridu(tridaJson);
        }

        static void SerializujXML(Trida trida, string cesta)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Trida));
            using (StreamWriter writer = new StreamWriter(cesta))
            {
                serializer.Serialize(writer, trida);
            }
        }

        static Trida NactiXML(string cesta)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Trida));
            using (StreamReader reader = new StreamReader(cesta))
            {
                return (Trida)serializer.Deserialize(reader);
            }
        }

        static void SerializujJSON(Trida trida, string cesta)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(trida, options);
            File.WriteAllText(cesta, json);
        }

        static Trida NactiJSON(string cesta)
        {
            string json = File.ReadAllText(cesta);
            return JsonSerializer.Deserialize<Trida>(json);
        }

        static void VypisTridu(Trida trida)
        {
            Console.WriteLine($"Třída: {trida.Nazev}");
            foreach (var s in trida.SeznamStudentu)
            {
                Console.WriteLine($"{s.Jmeno} {s.Prijmeni} – průměr: {s.Prumer():0.00}");
            }
        }
    }
}
