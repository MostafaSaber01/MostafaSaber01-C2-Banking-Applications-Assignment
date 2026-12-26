using System;
using System.Globalization;

// Smart Loan Management System
// Assignment restrictions: no user-defined classes, methods, arrays, collections or LINQ.

CultureInfo culture = CultureInfo.InvariantCulture;
CultureInfo textCulture = CultureInfo.GetCultureInfo("en-US");
CultureInfo.CurrentCulture = culture;
CultureInfo.CurrentUICulture = culture;

Console.WriteLine("============================================================");
Console.WriteLine("             SMART LOAN MANAGEMENT SYSTEM");
Console.WriteLine("============================================================");
Console.WriteLine();

// 1. Collect all twelve inputs in the required order.
Console.Write("Enter application date (dd/MM/yyyy): ");
DateTime applicationDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", culture);

Console.Write("Enter customer full name: ");
string enteredName = Console.ReadLine()!.Trim();
string fullName = textCulture.TextInfo.ToTitleCase(enteredName.ToLowerInvariant());

Console.Write("Enter national identification number: ");
string nationalId = Console.ReadLine()!.Trim();

Console.Write("Enter email address: ");
string email = Console.ReadLine()!.Trim().ToLowerInvariant();

Console.Write("Enter date of birth (dd/MM/yyyy): ");
DateTime dateOfBirth = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", culture);

Console.Write("Enter employment start date (dd/MM/yyyy): ");
DateTime employmentStartDate = DateTime.ParseExact(Console.ReadLine()!.Trim(), "dd/MM/yyyy", culture);

Console.Write("Enter monthly net income (EGP): ");
decimal monthlyNetIncome = decimal.Parse(Console.ReadLine()!.Trim(), NumberStyles.Number, culture);

Console.Write("Enter monthly living expenses (EGP): ");
decimal monthlyLivingExpenses = decimal.Parse(Console.ReadLine()!.Trim(), NumberStyles.Number, culture);

Console.Write("Enter existing monthly debt payments (EGP): ");
decimal existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine()!.Trim(), NumberStyles.Number, culture);

Console.Write("Enter requested financing amount (EGP): ");
decimal requestedAmount = decimal.Parse(Console.ReadLine()!.Trim(), NumberStyles.Number, culture);

Console.Write("Enter financing duration (months): ");
int durationInMonths = int.Parse(Console.ReadLine()!.Trim(), NumberStyles.Integer, culture);

Console.Write("Enter annual interest rate (%): ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine()!.Trim(), NumberStyles.Number, culture);

// 2. Validate in the exact assignment order. Print only the first error.
string validationError = string.Empty;
bool nationalIdIsValid = nationalId.Length == 14;

for (int i = 0; i < nationalId.Length; i++)
{
    if (nationalId[i] < '0' || nationalId[i] > '9')
    {
        nationalIdIsValid = false;
    }
}

if (!nationalIdIsValid)
{
    validationError = "Error: National identification number must contain exactly 14 digits.";
}
else if (dateOfBirth.Date > applicationDate.Date)
{
    validationError = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate.Date > applicationDate.Date)
{
    validationError = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate.Date < dateOfBirth.Date)
{
    validationError = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyNetIncome <= 0)
{
    validationError = "Error: Monthly net income must be greater than zero.";
}
else if (monthlyLivingExpenses < 0)
{
    validationError = "Error: Monthly living expenses cannot be negative.";
}
else if (existingMonthlyDebtPayments < 0)
{
    validationError = "Error: Existing monthly debt payments cannot be negative.";
}
else if (requestedAmount <= 0)
{
    validationError = "Error: Requested financing amount must be greater than zero.";
}
else if (durationInMonths <= 0)
{
    validationError = "Error: Financing duration must be greater than zero.";
}
else if (annualInterestRate < 0)
{
    validationError = "Error: Annual interest rate cannot be negative.";
}

if (validationError != string.Empty)
{
    Console.WriteLine(validationError);
    return;
}

// 3. Normalize and derive customer information.
string emailProvider = string.Empty;
int atPosition = email.LastIndexOf('@');
if (atPosition >= 0 && atPosition < email.Length - 1)
{
    emailProvider = email.Substring(atPosition + 1);
}

string maskedNationalId = "**********" + nationalId.Substring(10, 4);
string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd", culture) + "-" + nationalId.Substring(10, 4);

int customerAge = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Date < dateOfBirth.AddYears(customerAge).Date)
{
    customerAge--;
}

int employmentDurationMonths =
    (applicationDate.Year - employmentStartDate.Year) * 12 +
    applicationDate.Month - employmentStartDate.Month;

if (applicationDate.Date < employmentStartDate.AddMonths(employmentDurationMonths).Date)
{
    employmentDurationMonths--;
}

// 4. Financing plan calculations.
// All monetary rounding is to two decimals, midpoint away from zero (exact half upward).
decimal monthlyRate = annualInterestRate / 1200m;
decimal flatTotalInterest = decimal.Round(
    requestedAmount * annualInterestRate * durationInMonths / 1200m,
    2,
    MidpointRounding.AwayFromZero);

decimal flatMonthlyInstallment = decimal.Round(
    (requestedAmount + flatTotalInterest) / durationInMonths,
    2,
    MidpointRounding.AwayFromZero);

decimal flatTotalRepayment = requestedAmount + flatTotalInterest;

decimal reducingMonthlyInstallment;
if (annualInterestRate == 0)
{
    reducingMonthlyInstallment = decimal.Round(
        requestedAmount / durationInMonths,
        2,
        MidpointRounding.AwayFromZero);
}
else
{
    double rateForPower = (double)monthlyRate;
    double power = Math.Pow(1.0 + rateForPower, durationInMonths);
    decimal powerAsDecimal = (decimal)power;

    reducingMonthlyInstallment = decimal.Round(
        requestedAmount * monthlyRate * powerAsDecimal / (powerAsDecimal - 1m),
        2,
        MidpointRounding.AwayFromZero);
}

// Calculate reducing-balance interest using the same month-by-month rules as the schedule.
// This first pass is also performed for rejected applications because the comparison is required.
decimal reducingBalance = requestedAmount;
decimal reducingTotalInterest = 0m;

for (int paymentNumber = 1; paymentNumber <= durationInMonths; paymentNumber++)
{
    decimal monthlyInterest = decimal.Round(
        reducingBalance * monthlyRate,
        2,
        MidpointRounding.AwayFromZero);

    decimal monthlyPayment = reducingMonthlyInstallment;
    if (paymentNumber == durationInMonths)
    {
        monthlyPayment = reducingBalance + monthlyInterest;
    }

    decimal principalPaid = monthlyPayment - monthlyInterest;
    decimal closingBalance = reducingBalance - principalPaid;

    reducingTotalInterest += monthlyInterest;
    reducingBalance = closingBalance;
}

reducingTotalInterest = decimal.Round(reducingTotalInterest, 2, MidpointRounding.AwayFromZero);
decimal reducingTotalRepayment = requestedAmount + reducingTotalInterest;

// 5. Financial assessment. Use the reducing-balance regular installment.
decimal disposableIncomeBeforeFinancing =
    monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebtPayments;

decimal currentDebtToIncomeRatio =
    existingMonthlyDebtPayments / monthlyNetIncome * 100m;

decimal totalMonthlyDebtAfterFinancing =
    existingMonthlyDebtPayments + reducingMonthlyInstallment;

decimal updatedDebtToIncomeRatio =
    totalMonthlyDebtAfterFinancing / monthlyNetIncome * 100m;

decimal remainingMonthlyIncome =
    monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfterFinancing;

// 6. Risk classification is assigned to every valid application, approved or rejected.
string riskClassification;
if (updatedDebtToIncomeRatio <= 20m)
{
    riskClassification = "Low Risk";
}
else if (updatedDebtToIncomeRatio <= 30m)
{
    riskClassification = "Medium Risk";
}
else if (updatedDebtToIncomeRatio <= 40m)
{
    riskClassification = "High Risk";
}
else
{
    riskClassification = "Unacceptable Risk";
}

// 7. Evaluate all seven eligibility policies and retain every rejection reason.
bool ageIsEligible = customerAge >= 21 && customerAge <= 60;
bool incomeIsEligible = monthlyNetIncome >= 5000m;
bool employmentIsEligible = employmentDurationMonths >= 6;
bool durationIsEligible = durationInMonths >= 6 && durationInMonths <= 60;
bool amountIsEligible = requestedAmount <= 500000m;
bool debtRatioIsEligible = updatedDebtToIncomeRatio <= 40m;
bool remainingIncomeIsEligible = remainingMonthlyIncome >= 2000m;

bool applicationIsApproved =
    ageIsEligible &&
    incomeIsEligible &&
    employmentIsEligible &&
    durationIsEligible &&
    amountIsEligible &&
    debtRatioIsEligible &&
    remainingIncomeIsEligible;

// 8. Compare the two financing plans.
decimal installmentDifference = Math.Abs(flatMonthlyInstallment - reducingMonthlyInstallment);
decimal interestDifference = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerTotalCostPlan;
if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerTotalCostPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerTotalCostPlan = "Reducing Balance";
}
else
{
    lowerTotalCostPlan = "Both plans cost the same";
}

// 9. Print the complete report for every valid application.
Console.WriteLine();
Console.WriteLine("====================================================================================================");
Console.WriteLine("                         SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine("====================================================================================================");
Console.WriteLine($"Customer Reference                    : {customerReference}");
Console.WriteLine($"Application Date                      : {applicationDate:dd/MM/yyyy}");
Console.WriteLine("----------------------------------------------------------------------------------------------------");
Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"Full Name                             : {fullName}");
Console.WriteLine($"National ID                           : {maskedNationalId}");
Console.WriteLine($"Email                                 : {email}");
Console.WriteLine($"Email Provider                        : {emailProvider}");
Console.WriteLine($"Date of Birth                         : {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age                                   : {customerAge} years");
Console.WriteLine($"Employment Start Date                 : {employmentStartDate:dd/MM/yyyy}");
Console.WriteLine($"Employment Duration                   : {employmentDurationMonths} months");
Console.WriteLine("----------------------------------------------------------------------------------------------------");
Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"Financing Amount                      : {requestedAmount:N2} EGP");
Console.WriteLine($"Financing Duration                    : {durationInMonths} months");
Console.WriteLine($"Annual Interest Rate                  : {annualInterestRate:N2}%");
Console.WriteLine("----------------------------------------------------------------------------------------------------");
Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income                    : {monthlyNetIncome:N2} EGP");
Console.WriteLine($"Monthly Living Expenses               : {monthlyLivingExpenses:N2} EGP");
Console.WriteLine($"Existing Monthly Debt Payments        : {existingMonthlyDebtPayments:N2} EGP");
Console.WriteLine($"Disposable Income Before Financing    : {disposableIncomeBeforeFinancing:N2} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio          : {currentDebtToIncomeRatio:N2}%");
Console.WriteLine($"Total Monthly Debt After Financing    : {totalMonthlyDebtAfterFinancing:N2} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio          : {updatedDebtToIncomeRatio:N2}%");
Console.WriteLine($"Remaining Monthly Income              : {remainingMonthlyIncome:N2} EGP");
Console.WriteLine("----------------------------------------------------------------------------------------------------");
Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine("EGP                              Flat Interest       Reducing Balance          Difference");
Console.WriteLine($"Monthly Installment             {flatMonthlyInstallment,14:N2}       {reducingMonthlyInstallment,14:N2}       {installmentDifference,12:N2}");
Console.WriteLine($"Total Interest                  {flatTotalInterest,14:N2}       {reducingTotalInterest,14:N2}       {interestDifference,12:N2}");
Console.WriteLine($"Total Repayment                 {flatTotalRepayment,14:N2}       {reducingTotalRepayment,14:N2}       {repaymentDifference,12:N2}");
Console.WriteLine();
Console.WriteLine($"Lower Total Cost                      : {lowerTotalCostPlan}");
Console.WriteLine("----------------------------------------------------------------------------------------------------");
Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"Risk Classification                   : {riskClassification}");
Console.WriteLine($"Application Decision                  : {(applicationIsApproved ? "APPROVED" : "REJECTED")}");

if (!applicationIsApproved)
{
    Console.WriteLine("Rejection Reasons:");

    if (!ageIsEligible)
    {
        Console.WriteLine("- Customer age must be between 21 and 60 years.");
    }

    if (!incomeIsEligible)
    {
        Console.WriteLine("- Monthly net income must be at least 5,000.00 EGP.");
    }

    if (!employmentIsEligible)
    {
        Console.WriteLine("- Employment duration must be at least 6 completed months.");
    }

    if (!durationIsEligible)
    {
        Console.WriteLine("- Financing duration must be between 6 and 60 months.");
    }

    if (!amountIsEligible)
    {
        Console.WriteLine("- Requested financing amount must not exceed 500,000.00 EGP.");
    }

    if (!debtRatioIsEligible)
    {
        Console.WriteLine("- Updated debt-to-income ratio must not exceed 40.00%.");
    }

    if (!remainingIncomeIsEligible)
    {
        Console.WriteLine("- Remaining monthly income must be at least 2,000.00 EGP.");
    }
}
else
{
    DateTime firstPaymentDate = applicationDate.AddMonths(1);
    DateTime finalPaymentDate = applicationDate.AddMonths(durationInMonths);

    Console.WriteLine($"First Payment Date                    : {firstPaymentDate:dd/MM/yyyy}");
    Console.WriteLine($"Final Payment Date                    : {finalPaymentDate:dd/MM/yyyy}");
    Console.WriteLine("----------------------------------------------------------------------------------------------------");
    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine("No. Due Date       Opening Balance      Payment     Interest     Principal   Closing Balance");

    // Regenerate the schedule after approval. AddMonths is always applied to the original
    // application date, preserving dates such as 31/01 -> 28/02 -> 31/03 -> 30/04.
    decimal scheduleOpeningBalance = requestedAmount;

    for (int paymentNumber = 1; paymentNumber <= durationInMonths; paymentNumber++)
    {
        DateTime dueDate = applicationDate.AddMonths(paymentNumber);
        decimal scheduleInterest = decimal.Round(
            scheduleOpeningBalance * monthlyRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal schedulePayment = reducingMonthlyInstallment;
        if (paymentNumber == durationInMonths)
        {
            schedulePayment = scheduleOpeningBalance + scheduleInterest;
        }

        decimal schedulePrincipal = schedulePayment - scheduleInterest;
        decimal scheduleClosingBalance = scheduleOpeningBalance - schedulePrincipal;

        if (paymentNumber == durationInMonths)
        {
            scheduleClosingBalance = 0m;
            schedulePrincipal = scheduleOpeningBalance;
            schedulePayment = schedulePrincipal + scheduleInterest;
        }

        Console.WriteLine(
            $"{paymentNumber,3} {dueDate:dd/MM/yyyy} {scheduleOpeningBalance,18:N2} {schedulePayment,12:N2} {scheduleInterest,12:N2} {schedulePrincipal,12:N2} {scheduleClosingBalance,16:N2}");

        scheduleOpeningBalance = scheduleClosingBalance;
    }
}

Console.WriteLine("====================================================================================================");
