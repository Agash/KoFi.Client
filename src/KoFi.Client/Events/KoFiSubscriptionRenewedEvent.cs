using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a recurring renewal payment for an existing Ko-fi subscription.
/// </summary>
public sealed record KoFiSubscriptionRenewedEvent : KoFiSupporterEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiSubscriptionRenewedEvent"/> class.</summary>
    public KoFiSubscriptionRenewedEvent() { }

    [SetsRequiredMembers]
    internal KoFiSubscriptionRenewedEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
