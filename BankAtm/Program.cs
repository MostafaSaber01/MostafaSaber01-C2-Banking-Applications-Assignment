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

        static void DisplayMenu()
        {
            Console.Clear();

            Console.WriteLine("=====================================");
            Console.WriteLine("         Welcome to the ATM");
            Console.WriteLine("=====================================");

            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Withdraw Cash");
            Console.WriteLine("3. Deposit Cash");
            Console.WriteLine("4. Exit");

            Console.WriteLine("=====================================");
        }

        static void CheckBalance(decimal currentBalance)
        {
            Console.WriteLine($"Your current balance is: {currentBalance:N2} EGP");
        }

        static decimal Withdrawal(decimal currentBalance)
        {
            Console.Write("Enter amount to withdraw: ");
            bool isValidAmount = decimal.TryParse(Console.ReadLine(), out decimal withdrawalAmount);

            if (!isValidAmount || withdrawalAmount <= 0)
            {
                Console.WriteLine("Invalid amount. Please enter a positive number.");
            }

            else if (withdrawalAmount > currentBalance)
            {
                Console.WriteLine("Insufficient funds.");
            }

            else
            {
                currentBalance -= withdrawalAmount;
                Console.WriteLine($"You have withdrawn: {withdrawalAmount:N2} EGP");

            }

            return currentBalance;

        }

        static decimal Deposit(decimal currentBalance)
        {
            Console.Write("Enter amount to deposit: ");
            bool isValidAmount = decimal.TryParse(Console.ReadLine(), out decimal depositAmount);

            if (!isValidAmount || depositAmount <= 0)
            {
                Console.WriteLine("Invalid amount. Please enter a positive number.");
            }
            else
            {
                currentBalance += depositAmount;
                Console.WriteLine($"You have deposited: {depositAmount:N2} EGP");
            }
            Console.ReadLine();
            return currentBalance;
        }

        static void Main(string[] args)
        {
            AuthenticateUser();
            DisplayMenu();
            CheckBalance(5000);
            Withdrawal(5000);
            Deposit(5000);
        }
    }
}
