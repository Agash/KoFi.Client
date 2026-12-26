using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a Ko-fi donation event.
/// </summary>
public sealed record KoFiDonationEvent : KoFiSupporterEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiDonationEvent"/> class.</summary>
    public KoFiDonationEvent() { }

    [SetsRequiredMembers]
    internal KoFiDonationEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
