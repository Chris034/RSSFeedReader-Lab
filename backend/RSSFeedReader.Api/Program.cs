using RSSFeedReader.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SubscriptionStore>();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5213", "https://localhost:7213")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");

app.MapGet("/api/subscriptions", (SubscriptionStore store) =>
    Results.Ok(store.GetAll()))
    .WithName("ListSubscriptions");

app.MapPost("/api/subscriptions", (Subscription request, SubscriptionStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Url))
    {
        return Results.BadRequest(new ErrorResponse("A URL is required."));
    }

    var subscription = store.Add(request.Url);
    return Results.Ok(subscription);
})
.WithName("AddSubscription");

app.Run();

public partial class Program;
