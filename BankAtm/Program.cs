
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

        static void Withdrawal(
            ref decimal currentBalance,
            ref decimal dailyWithdrawn,
            ref int notes200,
            ref int notes100)
        {
            const decimal minimumWithdrawal = 100m;
            const decimal maximumWithdrawal = 5000m;
            const decimal dailyWithdrawalLimit = 10000m;

            Console.Write("Enter amount to withdraw: ");

            bool isValidAmount = decimal.TryParse(
                Console.ReadLine(),
                out decimal withdrawalAmount
            );

            if (!isValidAmount)
            {
                Console.WriteLine(
                    "Invalid amount. Please enter a valid number."
                );

                return;
            }


            // Minimum Withdrawal Validation

            if (withdrawalAmount < minimumWithdrawal)
            {
                Console.WriteLine(
                    "Minimum withdrawal amount is 100 EGP."
                );

                return;
            }


            // Maximum Withdrawal Validation

            if (withdrawalAmount > maximumWithdrawal)
            {
                Console.WriteLine(
                    "Maximum withdrawal amount is 5000 EGP."
                );

                return;
            }


            // Multiple of 100 Validation

            if (withdrawalAmount % 100m != 0)
            {
                Console.WriteLine(
                    "Withdrawal amount must be a multiple of 100 EGP."
                );

                return;
            }


            // Customer Balance Validation

            if (withdrawalAmount > currentBalance)
            {
                Console.WriteLine(
                    "Insufficient account balance."
                );

                return;
            }


            // Daily Withdrawal Limit Validation

            if (dailyWithdrawn + withdrawalAmount > dailyWithdrawalLimit)
            {
                decimal remainingDailyLimit =
                    dailyWithdrawalLimit - dailyWithdrawn;

                Console.WriteLine(
                    $"Daily withdrawal limit exceeded. " +
                    $"Remaining daily limit: {remainingDailyLimit:N2} EGP"
                );

                return;
            }


            // Calculate Available Banknotes

            int remainingAmount = (int)withdrawalAmount;

            int dispensed200 = Math.Min(
                remainingAmount / 200,
                notes200
            );

            remainingAmount -= dispensed200 * 200;

            int dispensed100 = Math.Min(
                remainingAmount / 100,
                notes100
            );

            remainingAmount -= dispensed100 * 100;


            // Exact Amount Availability Validation

            if (remainingAmount != 0)
            {
                Console.WriteLine(
                    "ATM cannot dispense the exact requested amount."
                );

                return;
            }


            // Commit Withdrawal Transaction

            currentBalance -= withdrawalAmount;

            dailyWithdrawn += withdrawalAmount;

            notes200 -= dispensed200;

            notes100 -= dispensed100;


            // Withdrawal Success Message

            Console.WriteLine("\nWithdrawal Successful!");

            Console.WriteLine("-------------------------------------");

            Console.WriteLine(
                $"Withdrawn Amount: {withdrawalAmount:N2} EGP"
            );

            Console.WriteLine($"200 EGP Notes: {dispensed200}");

            Console.WriteLine($"100 EGP Notes: {dispensed100}");

            Console.WriteLine("-------------------------------------");

            Console.WriteLine(
                $"Remaining Balance: {currentBalance:N2} EGP"
            );

            Console.WriteLine(
                $"Daily Withdrawn: {dailyWithdrawn:N2} EGP"
            );

            Console.WriteLine(
                $"Remaining ATM 200 EGP Notes: {notes200}"
            );

            Console.WriteLine(
                $"Remaining ATM 100 EGP Notes: {notes100}"
            );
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
            decimal currentBalance)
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
            decimal openingBalance,
            ref decimal dailyWithdrawn,
            ref int notes200,
            ref int notes100)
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
                            Withdrawal(
                                ref currentBalance,
                                ref dailyWithdrawn,
                                ref notes200,
                                ref notes100
                            );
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

            decimal dailyWithdrawn = 0m;

            int notes200 = 20;
            int notes100 = 30;

            RunApp(
                ref currentBalance,
                openingBalance,
                ref dailyWithdrawn,
                ref notes200,
                ref notes100
            );
        }
    }
}
