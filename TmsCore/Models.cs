public record EnrollmentRecord (
    string StudentId,
    string CourseCode,
    DateTime EnrolledAt
);

public class Course
{
    public required string Code { get; init; }
    public required string Title
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException(
               message: "Title cannot be empty or whitespace.",
               paramName: nameof(value)
            );
    }
    public int Capacity
    {
        get;
        set => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(
                paramName: nameof(value),
                message: "System constraint: Capacity must be greater than Zero"
            );
    }
    public int EnrolledCount { get; set; }
}

public class Student
{
    public required string Id { get; init; }
    public required string Name
    {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException(
                message: "Name cannot be empty or whitespace.",
                paramName: nameof(value)
            );
    }

    public int Age
    {
        get;
        set => field = value is >= 16 and <= 050
            ? value
            : throw new ArgumentOutOfRangeException(
                paramName: nameof(value),
                message: "Age must be between 16 and 100."
            );
    }

    public decimal GPA
    {
        get;
        set => field = value is >= 0.0m and <= 4.0m
            ? value
            : throw new ArgumentOutOfRangeException(
                paramName: nameof(value),
                message: "GPA must be between 0.0 and 4.0."
            );
    }
}

public interface IGradable
{
    string Title { get; }
    decimal CalculateGrade();
}


public class Quiz : IGradable
{
    public required string Title { get; init; }
    public required int CorrectAnswers { get; init; }
    public required int TotalQuestions { get; init; }

    public decimal CalculateGrade()
    {
        return TotalQuestions == 0
            ?  0m
            : (decimal)CorrectAnswers / TotalQuestions * 100m;
    }
}

public class LabAssignment : IGradable
{
    public required string Title { get; init; }
    public required decimal FunctionalityScore { get; init; }
    public required decimal CodeQualityScore { get; init; }

    public decimal CalculateGrade()
    {
        return (FunctionalityScore * 0.7m) + (CodeQualityScore * 0.3m);
    }
}