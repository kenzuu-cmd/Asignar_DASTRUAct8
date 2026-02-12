using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignar_DASTRUAct8
{
    // =======================
    // LINKED LIST CLASS
    // =======================
    class MunicipalitiesLinkedList
    {
        private LinkedList<Municipality> municipalities = new LinkedList<Municipality>();

        public void Insert(Municipality municipality)
        {
            municipalities.AddLast(municipality);
            Console.WriteLine("Municipality added successfully.\n");
        }

        public void Remove(string name)
        {
            foreach (var municipality in municipalities)
            {
                if (municipality.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    municipalities.Remove(municipality);
                    Console.WriteLine("Municipality removed successfully.\n");
                    return;
                }
            }
            Console.WriteLine("Municipality not found.\n");
        }

        public void Display()
        {
            if (municipalities.Count == 0)
            {
                Console.WriteLine("No Municipalities in the list.\n");
                return;
            }

            Console.WriteLine("=== Municipality List ===");
            foreach (var municipality in municipalities)
            {
                municipality.Display();
                Console.WriteLine();
            }
        }
    }
}

