
using System;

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
            ref int notes100,
            ref decimal totalWithdrawn)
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

            totalWithdrawn += withdrawalAmount;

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

        static void Deposit(
            ref decimal currentBalance,
            ref int notes200,
            ref int notes100,
            ref decimal depositedTotal)
        {
            const decimal depositLimit = 20000m;

            // Request the number of banknotes

            Console.Write("Enter the number of banknotes to deposit: ");

            bool isValidAmount = int.TryParse(
                Console.ReadLine(),
                out int notesAmount
            );


            // Validate the announced number of banknotes

            if (!isValidAmount || notesAmount <= 0)
            {
                Console.WriteLine(
                    "Invalid input. Please enter a positive whole number."
                );

                return;
            }


            // Track accepted banknotes during the current deposit

            int notes100Count = 0;
            int notes200Count = 0;

            decimal currentDeposit = 0m;


            // Read and validate each banknote

            for (int i = 0; i < notesAmount; i++)
            {
                Console.Write($"Enter banknote #{i + 1}: ");

                if (int.TryParse(
                    Console.ReadLine(),
                    out int noteValue))
                {
                    // Validate banknote denomination

                    if (noteValue != 100 && noteValue != 200)
                    {
                        Console.WriteLine(
                            "Rejected banknote. Only 100 EGP and 200 EGP banknotes are accepted."
                        );
                    }

                    // Check the deposit limit

                    else if (currentDeposit + noteValue > depositLimit)
                    {
                        Console.WriteLine(
                            "Deposit limit exceeded. Banknote rejected."
                        );
                    }

                    // Accept 100 EGP banknotes

                    else if (noteValue == 100)
                    {
                        notes100Count++;

                        currentDeposit += 100m;
                    }

                    // Accept 200 EGP banknotes

                    else if (noteValue == 200)
                    {
                        notes200Count++;

                        currentDeposit += 200m;
                    }
                }
                else
                {
                    Console.WriteLine(
                        "Invalid input. Please enter a valid banknote value."
                    );
                }
            }


            // Update the ATM's banknote inventory

            notes100 += notes100Count;

            notes200 += notes200Count;


            // Update the customer's balance

            if (currentDeposit > 0)
            {
                currentBalance += currentDeposit;

                depositedTotal += currentDeposit;


                // Display the deposit result

                Console.WriteLine(
                    $"\nSuccessfully deposited: {currentDeposit:N2} EGP"
                );

                Console.WriteLine(
                    $"Your new balance is: {currentBalance:N2} EGP"
                );

                Console.WriteLine(
                    $"200 EGP Notes Accepted: {notes200Count}"
                );

                Console.WriteLine(
                    $"100 EGP Notes Accepted: {notes100Count}"
                );
            }
            else
            {
                Console.WriteLine(
                    "\nNo deposit was made. No valid banknotes were accepted."
                );
            }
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
            decimal totalWithdrawn,
            decimal depositedTotal,
            decimal currentBalance)
        {
            Console.Clear();

            // Determine the balance status

            string balanceStatus;

            if (currentBalance > openingBalance)
            {
                balanceStatus = "Increased";
            }
            else if (currentBalance < openingBalance)
            {
                balanceStatus = "Decreased";
            }
            else
            {
                balanceStatus = "Unchanged";
            }


            // Display the session summary

            Console.WriteLine("=====================================");
            Console.WriteLine("           SESSION SUMMARY");
            Console.WriteLine("=====================================");

            Console.WriteLine(
                $"Opening Balance : {openingBalance,15:N2} EGP"
            );

            Console.WriteLine(
                $"Total Withdrawn : {totalWithdrawn,15:N2} EGP"
            );

            Console.WriteLine(
                $"Total Deposited : {depositedTotal,15:N2} EGP"
            );

            Console.WriteLine(
                $"Final Balance   : {currentBalance,15:N2} EGP"
            );

            Console.WriteLine("-------------------------------------");

            Console.WriteLine(
                $"Balance Status  : {balanceStatus}"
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
            ref int notes100,
            ref decimal totalWithdrawn,
            ref decimal depositedTotal)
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
                                ref notes100,
                                ref totalWithdrawn
                            );

                            break;


                        case 3:

                            Deposit(
                                ref currentBalance,
                                ref notes200,
                                ref notes100,
                                ref depositedTotal
                            );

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


            // Display Session Summary

            DisplaySessionSummary(
                openingBalance,
                totalWithdrawn,
                depositedTotal,
                currentBalance
            );
        }


        // Main

        static void Main(string[] args)
        {
            decimal openingBalance = 15000m;

            decimal currentBalance = openingBalance;

            decimal depositedTotal = 0m;

            decimal totalWithdrawn = 0m;

            decimal dailyWithdrawn = 0m;


            // ATM Banknote Inventory

            int notes200 = 20;

            int notes100 = 30;


            // Run ATM Application

            RunApp(
                ref currentBalance,
                openingBalance,
                ref dailyWithdrawn,
                ref notes200,
                ref notes100,
                ref totalWithdrawn,
                ref depositedTotal
            );
        }
    }
}
