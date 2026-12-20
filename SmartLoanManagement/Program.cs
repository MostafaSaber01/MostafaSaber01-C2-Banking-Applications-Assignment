using System.Linq;
namespace SmartLoanManagement
{
    internal class Program
    {
        static void HelloMessage()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SMART LOAN MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");
        }

        static DateTime ApplicationDate()
        {
            var applicationDate = DateTime.Now;
            Console.WriteLine($"Application Date: {applicationDate}");
            return applicationDate;
        }

        static string FullName()
        {
            Console.Write("Enter your full name: ");
            string fullName = Console.ReadLine()?.Trim() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Invalid full name. Please try again.");
                Console.Write("Enter your full name: ");
                fullName = Console.ReadLine()?.Trim() ?? string.Empty;
            }
            return fullName;
        }

        static string NationalID()
        {
            Console.Write("Enter your national ID: ");
            string nationalID = Console.ReadLine()?.Trim() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(nationalID) || nationalID.Length != 14 || !nationalID.All(char.IsDigit))
            {
                Console.WriteLine("Invalid national ID. Please try again.");
                Console.Write("Enter your national ID: ");
                nationalID = Console.ReadLine()?.Trim() ?? string.Empty;
            }
            return nationalID;
        }

        static void Main(string[] args)
        {
            HelloMessage();
            Console.WriteLine($"Application Date: {ApplicationDate()}");
            Console.WriteLine($"Full Name: {FullName()}");
            Console.WriteLine($"National ID: **********{NationalID()[10..14]}");
            Console.ReadLine();
        }
    }
}
