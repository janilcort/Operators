using System;

namespace EmployeeComparison
{
    // This is the main program class
    class Program
    {
        // The starting point of the program
        static void Main(string[] args)
        {
            // Create the first Employee object
            Employee employee1 = new Employee();
            employee1.Id = 1;                // Assign Id = 1
            employee1.FirstName = "John";    // Assign first name
            employee1.LastName = "Cortez";   // Assign last name

            // Create the second Employee object
            Employee employee2 = new Employee();
            employee2.Id = 1;                // Same Id as employee1
            employee2.FirstName = "Jane";    // Different first name
            employee2.LastName = "Smith";    // Different last name

            // Compare both employees using the overloaded "=="
            if (employee1 == employee2)
            {
                // If true, display this message
                Console.WriteLine("Both employees have the same ID. They are considered equal.");
            }
            else
            {
                // If false, display this message
                Console.WriteLine("The employees have different IDs. They are not equal.");
            }

            // Compare both employees using the overloaded "!="
            if (employee1 != employee2)
            {
                Console.WriteLine("The employees are not equal.");
            }
            else
            {
                Console.WriteLine("The employees are equal.");
            }

            // Keep console window open until user presses Enter
            Console.ReadLine();
        }
    }
}
