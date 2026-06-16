string studentName = "Abeba";
string studentId = "STU-001";

int enrollmentCount = 3;

decimal grantAmount = 1999.99m;

DateTime enrolledAt = DateTime.UtcNow;

string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

// ON handling null problems

// The ? means this variable is allowed to contain null.
string? region = null;

// 1. Null-conditional operator: ?.
// ToUpper() runs only when region is not null.
string? upperRegion = region?.ToUpper();

Console.WriteLine($"Region (conditional): {upperRegion}");


// 2. Null-coalescing operator: ??
// Use "Unassigned" when region is null.
string displayRegion = region ?? "Unassigned";

Console.WriteLine($"Region (coalesced): {displayRegion}");


// 3. Null-coalescing assignment operator: ??=
// Assign "Addis Ababa" only when region is currently null.
region ??= "Addis Ababa";

Console.WriteLine($"Region (assigned): {region}");