// Prints every Ko-fi webhook. README.md beside this file says how to run it.
using System.Globalization;
using KoFi.Client.AspNetCore;
using KoFi.Client.DependencyInjection;
using KoFi.Client.Events;
using KoFi.Client.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddKoFiClient();
await using WebApplication app = builder.Build();

string Setting(string key) =>
    app.Configuration[key]
    ?? throw new InvalidOperationException(
        $"Set {key} first: dotnet user-secrets set \"{key}\" \"<value>\""
    );

KoFiWebhookOptions options = new() { VerificationToken = Setting("KoFi:VerificationToken") };
app.MapKoFiWebhook("/webhooks/kofi", options, (received, context, cancellationToken) =>
    Console.Out.WriteLineAsync(Describe(received).AsMemory(), cancellationToken)
);
await app.RunAsync();

static string Describe(KoFiWebhookEvent received) =>
    received switch
    {
        KoFiSupporterEvent supporter => string.Create(
            CultureInfo.InvariantCulture,
            $"{supporter.FromName}: {supporter.Amount} {supporter.Currency} ({supporter.RawType}, {supporter.TierName ?? "no tier"}) {supporter.Message}"
        ),
        KoFiCommerceEvent order => string.Create(
            CultureInfo.InvariantCulture,
            $"{order.FromName}: {order.RawType} with {order.ShopItems?.Count ?? 0} items, {order.Amount} {order.Currency}"
        ),
        _ => $"{received.RawType} from {received.FromName}",
    };
