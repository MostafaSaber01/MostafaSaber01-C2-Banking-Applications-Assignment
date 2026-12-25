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
            while (true)
            {
                Console.Write("Enter application date (dd/MM/yyyy): ");

                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime applicationDate))
                {
                    return applicationDate;
                }

                Console.WriteLine("Invalid date. Please try again.");
            }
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

        static DateTime DateOfBirth(DateTime applicationDate)
        {
            while (true)
            {
                Console.Write("Enter your date of birth (dd/MM/yyyy): ");

                string dateOfBirthInput = Console.ReadLine()?.Trim() ?? string.Empty;

                bool isValidDateOfBirth = DateTime.TryParseExact(
                    dateOfBirthInput,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dateOfBirth
                );

                if (isValidDateOfBirth && dateOfBirth.Date < applicationDate.Date)
                {
                    return dateOfBirth;
                }

                Console.WriteLine("Invalid Date Of Birth. Please try again.");
            }
        }


        static DateTime EmploymentStartDate(DateTime applicationDate)
        {
            while (true)
            {
                Console.Write("Enter your date of Start Employment (dd/MM/yyyy): ");
                string employmentStartDateInput = Console.ReadLine()?.Trim() ?? string.Empty;
                bool isValidEmploymentStartDateInput = DateTime.TryParseExact(
                    employmentStartDateInput,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dateOfEmploymentStartDate
                );

                if (isValidEmploymentStartDateInput && dateOfEmploymentStartDate.Date <= applicationDate.Date)
                {
                    return dateOfEmploymentStartDate;
                }
                Console.WriteLine("Invalid Date Of Start Employment. Please try again.");

            }
        }


        static decimal MonthlyNetIncome()
        {
            while (true)
            {
                Console.Write("Enter your monthly net income (EGP): ");

                string userInput = Console.ReadLine()?.Trim() ?? string.Empty;

                bool isValidIncome = decimal.TryParse(userInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal netIncome);



                if (isValidIncome && netIncome > 0)
                {
                    return netIncome;
                }

                Console.WriteLine("Invalid income. Please enter a valid amount greater than zero.");
            }
        }


        static decimal MonthlyLivingExpenses()
        {
            while (true)
            {
                Console.Write("Enter Your Monthly Expenses: ");
                string userInputMonthlyExpenses = Console.ReadLine()?.Trim() ?? string.Empty;
                bool isValidExpenses = decimal.TryParse(userInputMonthlyExpenses, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal monthlyExpenses);

                if (isValidExpenses && monthlyExpenses >= 0)
                {
                    return monthlyExpenses;
                }

                Console.WriteLine("Invalid Expenses. Please enter a valid amount ");


            }
        }

        static decimal ExistingMonthlyDebtPayments()
        {
            while (true)
            {
                Console.Write("Enter Your Existing Monthly Debt Payments (EGP): ");
                string userInputDebtPayments = Console.ReadLine()?.Trim() ?? string.Empty;
                bool isValidDebtPayments = decimal.TryParse(userInputDebtPayments, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal monthlyDebtPayments);

                if (isValidDebtPayments && monthlyDebtPayments >= 0)
                {
                    return monthlyDebtPayments;
                }

                Console.WriteLine("Invalid Debt Payments. Please enter a valid amount greater than or equal to zero.");


            }
        }

        static decimal RequestedAmount()
        {
            while (true)
            {
                Console.Write("Enter Your Requested Loan Amount (EGP): ");
                string userInputRequestedAmount = Console.ReadLine()?.Trim() ?? string.Empty;
                bool isValidRequestedAmount = decimal.TryParse(userInputRequestedAmount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal requestedAmount);

                if (isValidRequestedAmount && requestedAmount > 0)
                {
                    return requestedAmount;
                }

                Console.WriteLine("Invalid Requested Amount. Please enter a valid amount greater than zero.");


            }
        }

        static int DurationInMonths()
        {
            while (true)
            {
                Console.Write("Enter Loan Duration (Months): ");

                string userInputDuration =
                    Console.ReadLine()?.Trim() ?? string.Empty;

                bool isValidDuration = int.TryParse(
                    userInputDuration,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int durationInMonths
                );

                if (isValidDuration && durationInMonths > 0)
                {
                    return durationInMonths;
                }

                Console.WriteLine(
                    "Invalid Duration. Please enter a valid number of months greater than zero."
                );
            }
        }


        static decimal AnnualInterestRate()
        {
            while (true)
            {
                Console.Write("Enter Annual Interest Rate (%): ");

                string userInputInterestRate =
                    Console.ReadLine()?.Trim() ?? string.Empty;

                bool isValidInterestRate = decimal.TryParse(
                    userInputInterestRate,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal annualInterestRate
                );

                if (isValidInterestRate && annualInterestRate > 0)
                {
                    return annualInterestRate;
                }

                Console.WriteLine(
                    "Invalid Interest Rate. Please enter a valid rate greater than zero."
                );
            }
        }





        static void Main(string[] args)
        {
            HelloMessage();
            DateTime appDate = ApplicationDate();
            //Console.WriteLine($"Application Date: {}");
            Console.WriteLine($"Full Name: {FullName()}");
            Console.WriteLine($"Email: {Email()}");
            Console.WriteLine($"National ID: **********{NationalID()[10..14]}");
            Console.WriteLine($"Date Of Birth {DateOfBirth(appDate)}");
            Console.WriteLine($"Monthly Net Income {MonthlyNetIncome()}");
            Console.ReadLine();
        }
    }
}
