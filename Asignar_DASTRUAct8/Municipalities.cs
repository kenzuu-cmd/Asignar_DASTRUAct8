using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignar_DASTRUAct8
{
    class Municipality
    {
        public string Name { get; protected set; }
        public int Population { get; protected set; }

        public Municipality(string name, int population)
        {
            Name = name;
            Population = population;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Name : {Name}");
            Console.WriteLine($"Population : {Population}");
        }
    }


    // DERIVED CLASS

    class Barangay : Municipality
    {
        public string BarangayName { get; set; }

        public Barangay(string name, int population, string barangayname)
            : base(name, population)
        {
            BarangayName = barangayname;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Barangay Name: {BarangayName}");
        }
    }
}
