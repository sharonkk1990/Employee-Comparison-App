
// Namespace for the application
namespace EmployeeComparisonApp
{
    // Main program class
    internal class Program
    {
        // Entry point of the application
        static void Main(string[] args)
        {
            // Create the first Employee object using the constructor
            Employee employee1 = new Employee(1, "John", "Smith");

            // Create the second Employee object using the constructor
            Employee employee2 = new Employee(1, "Jane", "Brown");

            // Compare the employees using the overloaded == operator
            bool areEqual = employee1 == employee2;

            // Display the comparison result
            Console.WriteLine("Employee 1 ID: " + employee1.Id);
            Console.WriteLine("Employee 2 ID: " + employee2.Id);
            Console.WriteLine("Are the employees equal? " + areEqual);

            // Compare the employees using the overloaded != operator
            bool areNotEqual = employee1 != employee2;

            // Display the result
            Console.WriteLine("Are the employees not equal? " + areNotEqual);

            // Pause the console window
            Console.ReadLine();
        }
    }
}