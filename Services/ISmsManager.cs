using Database.Servives;

public interface ISmsManager
{
    bool SendSms(string number, string message);
    int GetCredit();

}

public class GhasedakSms : ISmsManager
{
    public int GetCredit()
    {
        return 500000;
    }

    public bool SendSms(string number, string message)
    {
        Console.WriteLine($"Company : Ghasedak - Sms sent to {number} and message {message}");
        return true;
    }
}

public class TubaSms: ISmsManager
{
    public bool SendSms(string number, string message)
    {
        Console.WriteLine($"Company : Tuba - Sms sent to {number} and message {message}");
        return true;
    }

    public int GetCredit()
    {
        return 500000;
    }
    public void Hello()
    {
        
    }
}

public class MagfaSms : ISmsManager
{
    public bool SendSms(string number, string message)
    {
        Console.WriteLine($"Company : Magfa - Sms sent to {number} and message {message}");
        return true;
    }
      public int GetCredit()
    {
        return 500000;
    }
}
