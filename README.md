# KoFi.Client

[![NuGet](https://img.shields.io/nuget/v/KoFi.Client.svg?include_prereleases)](https://www.nuget.org/packages/KoFi.Client/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Receives [Ko-fi webhooks](https://ko-fi.com/manage/webhooks) in .NET: checks the verification token and turns each
delivery into a typed event. Webhooks are all Ko-fi offers; it has no API to call.

| Package | Holds |
| --- | --- |
| `KoFi.Client` | The webhook handler and the events. No web framework. |
| `KoFi.Client.AspNetCore` | `MapKoFiWebhook` for ASP.NET Core. |
| `KoFi.Client.DependencyInjection` | `AddKoFiClient` for the service collection. |

All run on .NET 11 and .NET 10 and are ready for Native AOT.

## Receive in ASP.NET Core

```csharp
using KoFi.Client.AspNetCore;
using KoFi.Client.DependencyInjection;
using KoFi.Client.Events;
using KoFi.Client.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddKoFiClient();
var app = builder.Build();

KoFiWebhookOptions options = new() { VerificationToken = builder.Configuration["KoFi:VerificationToken"]! };
app.MapKoFiWebhook("/webhooks/kofi", options, (received, context, ct) =>
{
    if (received is KoFiSupporterEvent supporter)
    {
        Console.WriteLine($"{supporter.FromName}: {supporter.Amount} {supporter.Currency}");
    }

    return Task.CompletedTask;
});

await app.RunAsync();
```

The verification token is on Ko-fi's webhook page under Advanced. When one address serves several creators, pass
`WebhookEndpointOptions<KoFiWebhookEvent, KoFiWebhookOptions>` instead and resolve the options for each request.

## Events

| Ko-fi's type | Event |
| --- | --- |
| Donation | `KoFiDonationEvent` |
| Subscription, first payment | `KoFiSubscriptionStartedEvent` |
| Subscription, later payments | `KoFiSubscriptionRenewedEvent` |
| Shop Order | `KoFiShopOrderEvent` |
| Commission | `KoFiCommissionEvent` |
| Referral | `KoFiReferralEvent` |
| anything else | `KoFiUnknownWebhookEvent` with the payload |

`IsPublic` is false when the supporter wants the message kept private: do not show it then.

## Receive anywhere else

```csharp
WebhookHandleResult<KoFiWebhookEvent> result = await new KoFiWebhookHandler().HandleAsync(request, options, ct);
```

`request` is a `WebhookRequest` with the method, content type and body your host received. Answer with
`result.Response`; `result.FailureReason` says for your log why a delivery was refused.

## Development

```bash
dotnet test --solution KoFi.Client.slnx
```

[The sample](samples/KoFi.Client.Sample) prints every webhook.
