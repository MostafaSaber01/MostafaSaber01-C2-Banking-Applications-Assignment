namespace BankAtm
{
    internal class Program
    {
        static string CheckUserPin()
        {
            Console.Write("Enter Your Pin: ");
            return Console.ReadLine() ?? "";
        }

        static bool AuthenticateUser()
        {
            int remainingAttempts = 3;

            while (remainingAttempts > 0)
            {
                string userPin = CheckUserPin();

                if (userPin == "1234")
                {
                    Console.WriteLine("\nAuthentication Successful!");
                    return true;
                }

                remainingAttempts--;

                if (remainingAttempts > 0)
                {
                    Console.WriteLine(
                        $"Incorrect PIN. Remaining Attempts: {remainingAttempts}"
                    );
                }
            }

            Console.WriteLine(
                "\nSORRY! Too many failed attempts. Your account has been locked."
            );

            return false;
        }
        static void Main(string[] args)
        {
            AuthenticateUser();
        }
    }
}
