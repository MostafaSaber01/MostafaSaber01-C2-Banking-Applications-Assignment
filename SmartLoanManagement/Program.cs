using System.Linq;
using System.Globalization;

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
            Console.Write("Enter application date (dd/MM/yyyy): ");

            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            return DateTime.ParseExact(input, "dd/MM/yyyy", null);
        }

        static string FullName()
        {
            var textInfo = CultureInfo.CurrentCulture.TextInfo;

            Console.Write("Enter your full name: ");

            string fullName = Console.ReadLine()?.Trim() ?? string.Empty;

            while (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Invalid full name. Please try again.");
                Console.Write("Enter your full name: ");

                fullName = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            return textInfo.ToTitleCase(fullName.ToLower());
        }

        static string NationalID()
        {
            Console.Write("Enter your national ID: ");

            string nationalID = Console.ReadLine()?.Trim() ?? string.Empty;

            while (
                string.IsNullOrWhiteSpace(nationalID) ||
                nationalID.Length != 14 ||
                !nationalID.All(char.IsDigit)
            )
            {
                Console.WriteLine("Invalid national ID. Please try again.");
                Console.Write("Enter your national ID: ");

                nationalID = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            return nationalID;
        }

        static string Email()
        {
            Console.Write("Enter your email: ");

            string email = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;

            while (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                Console.WriteLine("Invalid email. Please try again.");
                Console.Write("Enter your email: ");

                email = Console.ReadLine()?.Trim().ToLower() ?? string.Empty;
            }

            Console.WriteLine($"Email Provider: {email.Split('@')[1]}");

            return email;
        }

        static void Main(string[] args)
        {
            HelloMessage();

            Console.WriteLine($"Application Date: {ApplicationDate()}");
            Console.WriteLine($"Full Name: {FullName()}");
            Console.WriteLine($"Email: {Email()}");
            Console.WriteLine($"National ID: **********{NationalID()[10..14]}");

            Console.ReadLine();
        }
    }
}
