// Legacy implementation: using double for financial data
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;

Console.WriteLine($"Grant per student: {grantPerStudent}");
Console.WriteLine($"Total allocated: {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

decimal firstValue = 0.1m;
decimal secondValue = 0.2m;
decimal result = firstValue + secondValue;

Console.WriteLine($"0.1 + 0.2 = {result:R}");