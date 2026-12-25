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