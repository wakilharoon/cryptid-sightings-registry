using CryptidRegistry.Domain.Common;

namespace CryptidRegistry.Domain.Sightings;

public class Sighting
{
    public Guid Id { get; private set; }
    public Guid CryptidId { get; private set; }
    public Coordinates Location { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public DateTimeOffset ObservedAt { get; private set; }
    public Guid ReportedBy { get; private set; }
    public VerificationStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // For EF only. EF materializes entities through this and sets
    // properties directly via their private setters, bypassing the
    // birth logic in the public constructor. Application code cannot reach this.
    private Sighting()
    {
    }

    public Sighting(Guid cryptidId, Coordinates location, string description, DateTimeOffset observedAt, Guid reportedBy)
    {
        if (cryptidId == Guid.Empty)
            throw new ArgumentException("A sighting must reference a cryptid.", nameof(cryptidId));

        if (location == null)
            throw new ArgumentNullException(nameof(location), "A sighting must have a location.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("A sighting must have a description.", nameof(description));

        if (reportedBy == Guid.Empty)
            throw new ArgumentException("A sighting must record who reported it.", nameof(reportedBy));

        if (observedAt > DateTimeOffset.Now)
            throw new ArgumentException("A sighting cannot be observed in the future.", nameof(observedAt));

        Id = Guid.NewGuid();
        CryptidId = cryptidId;
        Location = location;
        Description = description;
        ObservedAt = observedAt;
        ReportedBy = reportedBy;
        Status = VerificationStatus.Submitted;
        CreatedAt = DateTimeOffset.Now;
    }

    public void StartReview() => TransitionTo(VerificationStatus.UnderReview);
    
    public void Verify() => TransitionTo(VerificationStatus.Verified);

    public void Debunk() => TransitionTo(VerificationStatus.Debunked);

    private void TransitionTo(VerificationStatus target)
    {
        var isAllowed = (Status, target) switch
        {
            (VerificationStatus.Submitted, VerificationStatus.UnderReview) => true,
            (VerificationStatus.UnderReview, VerificationStatus.Verified) => true,
            (VerificationStatus.UnderReview, VerificationStatus.Debunked) => true,
            (VerificationStatus.Verified, VerificationStatus.UnderReview) => true,
            (VerificationStatus.Debunked, VerificationStatus.UnderReview) => true,
            _ => false
        };

        if (!isAllowed)
            throw new InvalidStateTransitionException(Status, target);

        Status = target;
    }
}
