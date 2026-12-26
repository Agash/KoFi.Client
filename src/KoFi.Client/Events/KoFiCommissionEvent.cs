using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a Ko-fi commission event.
/// </summary>
public sealed record KoFiCommissionEvent : KoFiCommerceEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiCommissionEvent"/> class.</summary>
    public KoFiCommissionEvent() { }

    [SetsRequiredMembers]
    internal KoFiCommissionEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
