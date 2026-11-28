namespace SubscriptionsWinFormsLab2.Models;

public class MusicSubscription : Subscription
{
    private bool _offlineMode;
    private bool _familyAccess;

    public MusicSubscription() : base("Basic music subscription", 80)
    {
        _offlineMode = false;
        _familyAccess = false;
    }

    public MusicSubscription(string serviceName, decimal basePrice) : base(serviceName, basePrice)
    {
        _offlineMode = false;
        _familyAccess = false;
    }

    public MusicSubscription(string serviceName, decimal basePrice, bool offlineMode, bool familyAccess)
        : base(serviceName, basePrice)
    {
        OfflineMode = offlineMode;
        FamilyAccess = familyAccess;
    }

    public MusicSubscription(int id, string serviceName, decimal basePrice, bool offlineMode, bool familyAccess)
        : base(id, serviceName, basePrice)
    {
        OfflineMode = offlineMode;
        FamilyAccess = familyAccess;
    }

    public bool OfflineMode
    {
        get => _offlineMode;
        set => _offlineMode = value;
    }

    public bool FamilyAccess
    {
        get => _familyAccess;
        set => _familyAccess = value;
    }

    public void EnableOfflineMode() => OfflineMode = true;
    public void ToggleFamilyAccess() => FamilyAccess = !FamilyAccess;

    public override decimal CalculateTotalPrice(int months)
    {
        if (months < 1) throw new ArgumentException("Months must be greater than zero.");
        decimal multiplier = 1.0m;
        if (OfflineMode) multiplier += 0.15m;
        if (FamilyAccess) multiplier += 0.40m;
        return BasePrice * multiplier * months;
    }

    public override string GetInfo()
    {
        return $"Музыкальная подписка: {ServiceName}; базовая цена: {BasePrice}; офлайн: {(OfflineMode ? "да" : "нет")}; семейный доступ: {(FamilyAccess ? "да" : "нет")}";
    }
}
