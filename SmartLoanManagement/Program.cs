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
            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("Invalid full name. Please try again.");
                return FullName();
            }
            return fullName;
        }

        static void Main(string[] args)
        {
            HelloMessage();
            Console.WriteLine($"Application Date: {ApplicationDate()}");
            Console.WriteLine($"Full Name: {FullName()}");
            Console.ReadLine();
        }
    }
}
