using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents the first successful payment for a Ko-fi subscription.
/// </summary>
public sealed record KoFiSubscriptionStartedEvent : KoFiSupporterEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiSubscriptionStartedEvent"/> class.</summary>
    public KoFiSubscriptionStartedEvent() { }

    [SetsRequiredMembers]
    internal KoFiSubscriptionStartedEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
