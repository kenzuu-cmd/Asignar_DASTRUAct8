using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asignar_DASTRUAct8
{

    // STATIC USER INPUT CLASS
    // WITH EXCEPTION HANDLING

    static class UserInput
    {
        public static string GetString(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        public static int GetInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                try
                {
                    value = Convert.ToInt32(Console.ReadLine());
                    return value;
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }
        }
    }
}