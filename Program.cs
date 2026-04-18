using System;

namespace ResidenceManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("===== Residence Management System =====");
                Console.Write("Select Student Type (1: Undergrad, 2: Postgrad): ");
                int choice = int.Parse(Console.ReadLine());

                Console.Write("Enter Student Number: "); string id = Console.ReadLine();
                Console.Write("Enter Full Name: "); string name = Console.ReadLine();
                Console.Write("Enter Gender: "); string gender = Console.ReadLine();
                Console.Write("Enter Residence Name: "); string res = Console.ReadLine();
                Console.Write("Enter Base Fee: "); double fee = double.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter Year Of Study: "); int year = int.Parse(Console.ReadLine());
                    Console.Write("Enter Meal Plan Fee: "); double meal = double.Parse(Console.ReadLine());

                    UndergraduateStudent undergrad = new UndergraduateStudent(id, name, gender, res, fee, year, meal);
                    undergrad.DisplayInfo("STUDENT DETAILS");
                    Console.WriteLine($"Total Fee: {undergrad.CalculateMonthlyFee()}");
                }
                else
                {
                    Console.Write("Enter Research Fee: "); double research = double.Parse(Console.ReadLine());

                    PostgraduateStudent postgrad = new PostgraduateStudent(id, name, gender, res, fee, research);
                    postgrad.DisplayInfo("STUDENT DETAILS");
                    Console.WriteLine($"Total Fee: {postgrad.CalculateMonthlyFee()}");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter valid numbers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nProgram finished. Press any key to exit.");
                Console.ReadKey();
            }
        }
    }
}