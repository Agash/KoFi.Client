using System.Diagnostics.CodeAnalysis;
using KoFi.Client.Models;

namespace KoFi.Client.Events;

/// <summary>
/// Represents a Ko-fi referral event.
/// </summary>
public sealed record KoFiReferralEvent : KoFiSupporterEvent
{
    /// <summary>Initializes a new instance of the <see cref="KoFiReferralEvent"/> class.</summary>
    public KoFiReferralEvent() { }

    [SetsRequiredMembers]
    internal KoFiReferralEvent(KoFiPayload payload, decimal amount)
        : base(payload, amount) { }
}
