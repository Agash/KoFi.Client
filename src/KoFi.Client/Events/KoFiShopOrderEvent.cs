using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a Ko-fi shop order event.
/// </summary>
public sealed record KoFiShopOrderEvent : KoFiCommerceEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiShopOrderEvent"/> class.</summary>
    public KoFiShopOrderEvent() { }

    [SetsRequiredMembers]
    internal KoFiShopOrderEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
