using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignar_DASTRUAct8
{
    internal class Program
    {
        // ASIGNAR KENJI L. ACTIVITY 8:  Linked List in OOP
        static void Main(string[] args)
        {
            MunicipalitiesLinkedList list = new MunicipalitiesLinkedList();
            int choice;

            do
            {
                Console.Clear(); // Clear before showing the menu

                Console.WriteLine("MENU");
                Console.WriteLine("1. Add Municipality");
                Console.WriteLine("2. Remove Municipality");
                Console.WriteLine("3. Display Municipalities");
                Console.WriteLine("4. Exit");

                choice = UserInput.GetInt("Choose an option: ");

                if (choice == 1)
                {
                    Console.Clear(); // Optional: clear before input
                    string name = UserInput.GetString("Name: ");
                    int population = UserInput.GetInt("Population: ");
                    string barangay = UserInput.GetString("Barangay: ");
                    list.Insert(new Barangay(name, population, barangay));
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    string name = UserInput.GetString("Enter municipality name to remove: ");
                    list.Remove(name);
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    list.Display();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    Console.WriteLine("Exiting program...");
                    Console.ReadLine();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Invalid choice.");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }

            } while (choice != 4);
        }
    }
}