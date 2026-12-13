class Person
{
    public string Name = string.Empty;

    public Person(string name)
    {
        Name = name;
    } 

    public void Introduce()
    {
        Console.WriteLine($"Hello, I am {Name}!");
    }
}


class Student : Person
{
    public string Course = string.Empty;

    public Student(string name, string course) : base(name)
    {
        Course = course;
    }
}

class Program
{
    static void Main()
    {
        var student = new Student("Ali", "C#");
        student.Introduce();
        Console.WriteLine("Course name: " + student.Course);
    }
}