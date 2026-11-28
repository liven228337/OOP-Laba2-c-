namespace SubscriptionsWinFormsLab2.Models;

public class VideoSubscription : Subscription
{
    private string _videoQuality;
    private int _screensCount;

    public VideoSubscription() : base("Basic video subscription", 100)
    {
        _videoQuality = "HD";
        _screensCount = 1;
    }

    public VideoSubscription(string serviceName, decimal basePrice) : base(serviceName, basePrice)
    {
        _videoQuality = "HD";
        _screensCount = 1;
    }

    public VideoSubscription(string serviceName, decimal basePrice, string videoQuality, int screensCount)
        : base(serviceName, basePrice)
    {
        VideoQuality = videoQuality;
        ScreensCount = screensCount;
    }

    public VideoSubscription(int id, string serviceName, decimal basePrice, string videoQuality, int screensCount)
        : base(id, serviceName, basePrice)
    {
        VideoQuality = videoQuality;
        ScreensCount = screensCount;
    }

    public string VideoQuality
    {
        get => _videoQuality;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Video quality cannot be empty.");
            string normalized = value.Trim();
            if (normalized != "HD" && normalized != "FullHD" && normalized != "4K")
                throw new ArgumentException("Video quality must be HD, FullHD or 4K.");
            _videoQuality = normalized;
        }
    }

    public int ScreensCount
    {
        get => _screensCount;
        set
        {
            if (value < 1) throw new ArgumentException("Screens count must be greater than zero.");
            _screensCount = value;
        }
    }

    public void ChangeQuality(string newQuality) => VideoQuality = newQuality;
    public void AddScreen() => ScreensCount++;

    public override decimal CalculateTotalPrice(int months)
    {
        if (months < 1) throw new ArgumentException("Months must be greater than zero.");

        decimal qualityMultiplier = VideoQuality switch
        {
            "HD" => 1.0m,
            "FullHD" => 1.2m,
            "4K" => 1.5m,
            _ => 1.0m
        };

        int extraScreens = ScreensCount > 1 ? ScreensCount - 1 : 0;
        decimal screensMultiplier = 1.0m + extraScreens * 0.10m;
        return BasePrice * qualityMultiplier * screensMultiplier * months;
    }

    public override string GetInfo()
    {
        return $"Видео-подписка: {ServiceName}; базовая цена: {BasePrice}; качество: {VideoQuality}; экранов: {ScreensCount}";
    }
}
