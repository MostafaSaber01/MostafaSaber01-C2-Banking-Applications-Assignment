
namespace BankAtm
{
    internal class Program
    {
        // Authentication

        static string CheckUserPin()
        {
            Console.Write("Enter Your PIN: ");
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

        // Main Menu

        static void DisplayMenu()
        {
            Console.Clear();

            Console.WriteLine("=====================================");
            Console.WriteLine("          Welcome to the ATM");
            Console.WriteLine("=====================================");

            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Withdraw Cash");
            Console.WriteLine("3. Deposit Cash");
            Console.WriteLine("4. Exit");

            Console.WriteLine("=====================================");
        }

        // Check Balance

        static void CheckBalance(decimal currentBalance)
        {
            Console.WriteLine(
                $"Your Current Balance: {currentBalance:N2} EGP"
            );
        }

        // Withdrawal

        static decimal Withdrawal(decimal currentBalance)
        {
            Console.Write("Enter amount to withdraw: ");

            bool isValidAmount = decimal.TryParse(
                Console.ReadLine(),
                out decimal withdrawalAmount
            );

            if (!isValidAmount || withdrawalAmount <= 0)
            {
                Console.WriteLine(
                    "Invalid amount. Please enter a positive number."
                );
            }
            else if (withdrawalAmount > currentBalance)
            {
                Console.WriteLine("Insufficient funds.");
            }
            else
            {
                currentBalance -= withdrawalAmount;

                Console.WriteLine(
                    $"You have withdrawn: {withdrawalAmount:N2} EGP"
                );
            }

            return currentBalance;
        }

        // Deposit

        static decimal Deposit(decimal currentBalance)
        {
            Console.Write("Enter amount to deposit: ");

            bool isValidAmount = decimal.TryParse(
                Console.ReadLine(),
                out decimal depositAmount
            );

            if (!isValidAmount || depositAmount <= 0)
            {
                Console.WriteLine(
                    "Invalid amount. Please enter a positive number."
                );
            }
            else
            {
                currentBalance += depositAmount;

                Console.WriteLine(
                    $"You have deposited: {depositAmount:N2} EGP"
                );
            }

            return currentBalance;
        }

        // Exit

        static void Exit()
        {
            Console.WriteLine(
                "Thank you for using the ATM. Goodbye!"
            );
        }

        // Session Summary

        static void DisplaySessionSummary(
            decimal openingBalance,
            decimal currentBalance
        )
        {
            Console.Clear();

            Console.WriteLine("=====================================");
            Console.WriteLine("           SESSION SUMMARY");
            Console.WriteLine("=====================================");

            Console.WriteLine(
                $"Opening Balance : {openingBalance,15:N2} EGP"
            );

            Console.WriteLine(
                $"Closing Balance : {currentBalance,15:N2} EGP"
            );

            Console.WriteLine("-------------------------------------");

            Console.WriteLine(
                $"Net Change      : {currentBalance - openingBalance,15:N2} EGP"
            );

            Console.WriteLine("=====================================");
            Console.WriteLine("     Thank you for using our ATM!");
            Console.WriteLine("=====================================");
        }

        // ATM Application

        static void RunApp(
            ref decimal currentBalance,
            decimal openingBalance
        )
        {
            if (!AuthenticateUser())
            {
                return;
            }

            bool isActiveLoop = true;

            while (isActiveLoop)
            {
                DisplayMenu();

                Console.Write("Enter your choice: ");

                bool isValidChoice = int.TryParse(
                    Console.ReadLine(),
                    out int choice
                );

                if (!isValidChoice)
                {
                    Console.WriteLine(
                        "Invalid choice! Please enter a valid number."
                    );
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            CheckBalance(currentBalance);
                            break;

                        case 2:
                            currentBalance = Withdrawal(currentBalance);
                            break;

                        case 3:
                            currentBalance = Deposit(currentBalance);
                            break;

                        case 4:
                            Exit();
                            isActiveLoop = false;
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid choice. Please select a valid option."
                            );
                            break;
                    }
                }

                if (isActiveLoop)
                {
                    Console.WriteLine(
                        "\nPress any key to return to the menu..."
                    );

                    Console.ReadKey();
                }
            }

            DisplaySessionSummary(
                openingBalance,
                currentBalance
            );
        }

        // Main

        static void Main(string[] args)
        {
            decimal openingBalance = 15000m;
            decimal currentBalance = openingBalance;

            RunApp(
                ref currentBalance,
                openingBalance
            );
        }
    }
}
