namespace CryptidRegistry.Domain.Sightings;

public sealed class InvalidStateTransitionException : Exception
{
    public VerificationStatus From { get; }
    public VerificationStatus To { get; }

    public InvalidStateTransitionException(VerificationStatus from, VerificationStatus to)
        : base($"A sighting cannot move from '{from}' to '{to}'.")
    {
        From = from;
        To = to;
    }
}
