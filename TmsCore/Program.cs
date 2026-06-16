void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");

    foreach (IGradable item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}% ");
    }
}

IGradable[] cohortAssessments = [
    new Quiz {
        Title = "C# Basics",
        CorrectAnswers = 18,
        TotalQuestions = 20
    },

    new LabAssignment {
        Title = "Registration API",
        FunctionalityScore = 90m,
        CodeQualityScore = 85m
    }
];

Console.Clear();
PrintGradeReport(cohortAssessments);
Console.ReadKey();