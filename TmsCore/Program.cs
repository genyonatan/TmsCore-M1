Console.Clear();

var student = new Student
{
    Id = "S1",
    Name = "Abeba",
    Age = 20,
    GPA = 3.8m
};



Console.WriteLine(
    $"Student: {student.Name}, Age: {student.Age}, GPA: {student.GPA}"
);


try
{
    var invalidName = new Student
    {
        Id = "S2",
        Name = "",
        Age = 20,
        GPA = 3.0m
    };
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid name: {ex.Message}");
}

try
{
    var invalidAge = new Student
    {
        Id = "S3",
        Name = "Test",
        Age = 12,
        GPA = 3.0m
    };
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Invalid age: {ex.Message}");
}

try
{
    var invalidGpa = new Student
    {
        Id = "S4",
        Name = "Test",
        Age = 20,
        GPA = 5.0m
    };
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Invalid GPA: {ex.Message}");
}

Console.ReadKey();