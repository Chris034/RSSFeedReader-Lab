# Quickstart: Validate Feed Subscription MVP

## Prerequisites

- A supported .NET SDK with ASP.NET Core Web API and Blazor WebAssembly templates.
- Backend and frontend launch ports configured consistently.
- A browser on Windows, macOS, or Linux.

## 1. Start the backend

From the repository root:

```powershell
dotnet run --project backend/RSSFeedReader.Api
```

Confirm that the backend responds on `http://localhost:5151` and that CORS allows the configured
frontend origin.

## 2. Start the frontend

In a second terminal:

```powershell
dotnet run --project frontend/RSSFeedReader.UI
```

Open the frontend URL shown by the launch configuration, normally `http://localhost:5213`.

## 3. Verify the MVP

1. Open the subscription page and confirm that the empty state is visible.
2. Enter `https://devblogs.microsoft.com/dotnet/feed/` and submit.
3. Confirm that the URL appears in the list without a page reload.
4. Add a second valid URL and confirm that both entries are displayed.
5. Submit an empty value and confirm that it is rejected with a visible required-value message.
6. Restart the backend and confirm that the list is empty.

## 4. Run automated tests

```powershell
dotnet test backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj
```

Expected coverage includes empty-submission rejection, successful add behavior, list retrieval,
and session reset after process restart.
