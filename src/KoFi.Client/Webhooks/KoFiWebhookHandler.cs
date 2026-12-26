using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Web;
using Agash.Webhook.Abstractions;
using KoFi.Client.Events;
using KoFi.Client.Json;
using KoFi.Client.Models;
using KoFi.Client.Options;

namespace KoFi.Client.Webhooks;

/// <summary>
/// Reads Ko-fi's webhook deliveries: a form with one field, <c>data</c>, holding JSON that carries the account's
/// verification token. The handler keeps no state, so one instance serves every account.
/// </summary>
public sealed class KoFiWebhookHandler : WebhookHandler<KoFiWebhookEvent, KoFiWebhookOptions>
{
    /// <inheritdoc/>
    protected override string MediaType => "application/x-www-form-urlencoded";

    /// <inheritdoc/>
    protected override Task<WebhookHandleResult<KoFiWebhookEvent>> HandleDeliveryAsync(
        WebhookRequest request,
        KoFiWebhookOptions options,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);
        return Task.FromResult(Read(request, options.VerificationToken));
    }

    private static WebhookHandleResult<KoFiWebhookEvent> Read(
        WebhookRequest request,
        string verificationToken
    )
    {
        string? json = HttpUtility.ParseQueryString(Encoding.UTF8.GetString(request.Body.Span))[
            "data"
        ];
        if (string.IsNullOrWhiteSpace(json))
        {
            return Rejected(HttpStatusCode.BadRequest, "The form has no 'data' field.");
        }

        KoFiPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize(
                json,
                KoFiJsonSerializerContext.Default.KoFiPayload
            );
        }
        catch (JsonException ex)
        {
            return Rejected(
                HttpStatusCode.BadRequest,
                $"The 'data' field is not a Ko-fi payload: {ex.Message}"
            );
        }

        if (!WebhookSignature.IsToken(verificationToken, payload?.VerificationToken))
        {
            return Rejected(
                HttpStatusCode.Unauthorized,
                "The verification token is not this account's."
            );
        }

        if (
            payload is null
            || !decimal.TryParse(
                payload.Amount,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount
            )
        )
        {
            return WebhookHandleResult.Unread<KoFiWebhookEvent>(
                $"The amount '{payload?.Amount}' is not a number."
            );
        }

        KoFiWebhookEvent webhookEvent = EventOf(payload, amount, json);
        return WebhookHandleResult.Accepted(
            webhookEvent,
            isKnownEvent: webhookEvent is not KoFiUnknownWebhookEvent
        );
    }

    private static WebhookHandleResult<KoFiWebhookEvent> Rejected(
        HttpStatusCode status,
        string reason
    ) => WebhookHandleResult.Rejected<KoFiWebhookEvent>((int)status, reason);

    private static KoFiWebhookEvent EventOf(KoFiPayload payload, decimal amount, string json) =>
        payload.Type switch
        {
            "Donation" => new KoFiDonationEvent(payload, amount),
            "Subscription"
                when payload is { IsSubscriptionPayment: true, IsFirstSubscriptionPayment: true } =>
                new KoFiSubscriptionStartedEvent(payload, amount),
            "Subscription" when payload.IsSubscriptionPayment => new KoFiSubscriptionRenewedEvent(
                payload,
                amount
            ),
            "Shop Order" => new KoFiShopOrderEvent(payload, amount),
            "Commission" => new KoFiCommissionEvent(payload, amount),
            "Referral" => new KoFiReferralEvent(payload, amount),
            _ => new KoFiUnknownWebhookEvent(payload, amount, JsonElement.Parse(json)),
        };
}
