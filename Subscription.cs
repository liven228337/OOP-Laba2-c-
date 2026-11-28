namespace SubscriptionsWinFormsLab2.Models;

public abstract class Subscription
{
    private int _id;
    private string _serviceName;
    private decimal _basePrice;

    protected Subscription()
    {
        _id = 0;
        _serviceName = "Unknown service";
        _basePrice = 0;
    }

    protected Subscription(string serviceName, decimal basePrice)
    {
        Id = 0;
        ServiceName = serviceName;
        BasePrice = basePrice;
    }

    protected Subscription(int id, string serviceName, decimal basePrice)
    {
        Id = id;
        ServiceName = serviceName;
        BasePrice = basePrice;
    }

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0) throw new ArgumentException("Id cannot be negative.");
            _id = value;
        }
    }

    public string ServiceName
    {
        get => _serviceName;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Service name cannot be empty.");
            _serviceName = value;
        }
    }

    public decimal BasePrice
    {
        get => _basePrice;
        set
        {
            if (value < 0) throw new ArgumentException("Base price cannot be negative.");
            _basePrice = value;
        }
    }

    public abstract decimal CalculateTotalPrice(int months);
    public abstract string GetInfo();
}
