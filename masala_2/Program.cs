class Employee
{
    public string Name = string.Empty;
    public string Department = string.Empty;

    public Employee(string name, string department)
    {
        Name = name;
        Department = department;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
    }
}

class Developer : Employee
{
   public string  ProgrammingLanguage = string.Empty;
   public Developer(string name, string department, string programmingLanguage):base(name, department)
    {
        ProgrammingLanguage = programmingLanguage;
    }
}

class Designer : Employee
{
    public string DesignTool = string.Empty;
    public Designer(string name, string department, string designTool) : base(name, department)
    {
        DesignTool = designTool;
    }
}

class Program
{
    static void Main()
    {
        var developer = new Developer("Ali", "IT", "C#");
        var designer = new Designer("Anna", "Design", "Figma");

        developer.ShowInfo();
        Console.WriteLine(developer.ProgrammingLanguage);

        designer.ShowInfo();
        Console.WriteLine(designer.DesignTool);
    }
}