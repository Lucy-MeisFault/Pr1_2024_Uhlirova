using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serializace
{
    public class Student
    {
        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public List<int> Znamky { get; set; }

        // Parameterless constructor for serialization
        public Student() { }

        public Student(string jmeno, string prijmeni, List<int> znamky)
        {
            Jmeno = jmeno;
            Prijmeni = prijmeni;
            Znamky = znamky;
        }

        public double Prumer()
        {
            if (Znamky == null || Znamky.Count == 0)
                return 0;
            double sum = 0;
            foreach (int z in Znamky) sum += z;
            return sum / Znamky.Count;
        }
    }
}
