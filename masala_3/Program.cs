class Device(string model)
{
    private  string _model = model;
    protected string Model => _model;
    public void ShowModel()
    {
        Console.WriteLine($"Model: {Model}");
    }
}

class Phone : Device
{
    public Phone(string model) : base(model)
    {
        
    }
    public void ShowPhoneModel()
    {
        ShowModel();
    }
    
    
}

class Program
{
    static void Main()
    {
        var phone = new Phone("Pixel");

        phone.ShowModel();
        phone.ShowPhoneModel();
    }
}