namespace CryptidRegistry.Domain.Sightings;

public sealed class InvalidStateTransitionException(VerificationStatus from, VerificationStatus to) : Exception($"A sighting cannot move from '{from}' to '{to}'.")
{
    public VerificationStatus From { get; } = from;
    public VerificationStatus To { get; } = to;
}
