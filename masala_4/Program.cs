class Notification(string title)
{
    public string Title{get;} = title;
}

class EmailNotification(string title, string emailAddress): Notification(title)
{
    public string EmailAddress {get;} = emailAddress;
}

class SmsNotification(string title, string phoneNumber) : Notification(title)
{
    public string PhoneNumber {get;} = phoneNumber;
}

class Program
{
    static void Main()
    {
        Notification Email = new EmailNotification("Xush kelibsiz!", "user123@gmail.com");
        Notification Sms = new SmsNotification("Tasdiqlash kodi", "+998901234567");
       
        if(Email is EmailNotification email)
        {
            System.Console.WriteLine(email.EmailAddress);
        }
        
        SmsNotification? result = Email  as SmsNotification;
        if(result != null)
        {
            System.Console.WriteLine($"Title: {result.Title}");
        }
        else
        {
            System.Console.WriteLine("Email is not a Sms notification");
        }

        SmsNotification? result2 = Sms as SmsNotification;
        if(result2 != null)
        {
            System.Console.WriteLine($"Number: {result2.PhoneNumber}");
        }
        else
        {
            System.Console.WriteLine("Sms is not a Sms notification");
        }


    }
}