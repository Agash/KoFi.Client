using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a normalized Ko-fi supporter event.
/// </summary>
/// <remarks>
/// Supporter events include audience support actions such as donations, subscriptions,
/// subscription renewals, and referrals.
/// </remarks>
public closed record KoFiSupporterEvent : KoFiWebhookEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiSupporterEvent"/> class.</summary>
    protected KoFiSupporterEvent() { }

    [SetsRequiredMembers]
    private protected KoFiSupporterEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount)
    {
        TierName = payload.TierName;
    }

    /// <summary>
    /// Gets the Ko-fi membership tier name, if present.
    /// </summary>
    public string? TierName { get; init; }
}
