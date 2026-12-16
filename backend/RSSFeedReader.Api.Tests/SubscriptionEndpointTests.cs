using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionEndpointTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    public SubscriptionEndpointTests()
    {
        factory = new WebApplicationFactory<Program>();
        client = factory.CreateClient();
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
    }

    [Fact]
    public async Task GetSubscriptions_ReturnsEmptyListInitially()
    {
        var subscriptions = await client.GetFromJsonAsync<List<Subscription>>("/api/subscriptions");

        Assert.Empty(subscriptions!);
    }

    [Fact]
    public async Task PostSubscription_AddsValidUrlExactlyAsSubmitted()
    {
        var url = " https://devblogs.microsoft.com/dotnet/feed/ ";

        var response = await client.PostAsJsonAsync("/api/subscriptions", new Subscription(url));
        var subscription = await response.Content.ReadFromJsonAsync<Subscription>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(url, subscription!.Url);
    }

    [Fact]
    public async Task PostSubscription_RejectsWhitespaceUrl()
    {
        var response = await client.PostAsJsonAsync("/api/subscriptions", new Subscription("   "));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetSubscriptions_ReturnsMultipleEntries()
    {
        await client.PostAsJsonAsync("/api/subscriptions", new Subscription("https://example.com/feed-one"));
        await client.PostAsJsonAsync("/api/subscriptions", new Subscription("https://example.com/feed-two"));

        var subscriptions = await client.GetFromJsonAsync<List<Subscription>>("/api/subscriptions");

        Assert.Contains(subscriptions!, item => item.Url == "https://example.com/feed-one");
        Assert.Contains(subscriptions!, item => item.Url == "https://example.com/feed-two");
    }

    [Fact]
    public void SubscriptionStore_ResetsWithNewStoreInstance()
    {
        var firstStore = new SubscriptionStore();
        firstStore.Add("https://example.com/feed");

        var restartedStore = new SubscriptionStore();

        Assert.Empty(restartedStore.GetAll());
    }
}
