class Course(string name)
{
    public string Name {get; } = name;
}

class LearningPlatform(string name)
{
    public string Name {get;} = name;
}

class OnlineCourse(string name, LearningPlatform platform): Course(name)
{
    public LearningPlatform Platform {get;}= platform;
}

class Program
{
    static void Main()
    {
        LearningPlatform platform = new("Online");
        OnlineCourse course = new("C#", platform);
        Console.WriteLine($"Platform Name: {course.Platform.Name}");
        Console.WriteLine($"Course Name: {course.Name}");


    }
}