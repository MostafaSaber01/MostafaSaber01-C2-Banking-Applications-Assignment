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
            Console.WriteLine($"Application Date: {DateTime.Now}");
            Console.ReadLine();
            return DateTime.Now;
        }

        static void Main(string[] args)
        {
            HelloMessage();
            Console.WriteLine($"Application Date: {ApplicationDate()}");
        }
    }
}
