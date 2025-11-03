using System;

namespace EmployeeComparison
{
    // This class represents an Employee with basic information
    public class Employee
    {
        // Property to hold employee ID
        public int Id { get; set; }

        // Property to hold employee's first name
        public string FirstName { get; set; }

        // Property to hold employee's last name
        public string LastName { get; set; }

        // Overload the "==" operator to compare two Employee objects by their Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both objects point to the same memory, they are equal
            if (ReferenceEquals(emp1, emp2))
                return true;

            // If one is null and the other is not, they are not equal
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
                return false;

            // Compare the Ids of both employees
            return emp1.Id == emp2.Id;
        }

        // Overload the "!=" operator (must always be done in pairs)
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Return the opposite of the "==" comparison
            return !(emp1 == emp2);
        }

        // Override Equals method to make sure it matches the overloaded "=="
        public override bool Equals(object obj)
        {
            // Check if the object is an Employee before comparing
            if (obj is Employee otherEmployee)
                return this.Id == otherEmployee.Id;

            // If not an Employee, return false
            return false;
        }

        // Override GetHashCode for consistent behavior when using collections
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}

