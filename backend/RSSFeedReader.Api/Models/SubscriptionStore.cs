namespace RSSFeedReader.Api.Models;

public sealed class SubscriptionStore
{
    private readonly object syncRoot = new();
    private readonly List<Subscription> subscriptions = [];

    public Subscription Add(string url)
    {
        var subscription = new Subscription(url);

        lock (syncRoot)
        {
            subscriptions.Add(subscription);
        }

        return subscription;
    }

    public IReadOnlyList<Subscription> GetAll()
    {
        lock (syncRoot)
        {
            return subscriptions.ToArray();
        }
    }
}
