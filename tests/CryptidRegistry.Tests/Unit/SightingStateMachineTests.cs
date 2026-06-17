using CryptidRegistry.Domain.Common;
using CryptidRegistry.Domain.Sightings;

namespace CryptidRegistry.Tests.Unit;

public class SightingStateMachineTests
{
    private static Sighting NewSighting() =>
        new(
            cryptidId: Guid.NewGuid(),
            location: new Coordinates(0, 0),
            description: "A test sighting.",
            observedAt: DateTimeOffset.UtcNow.AddDays(-1),
            reportedBy: Guid.NewGuid());

    [Fact]
    public void NewSighting_StartsAsSubmitted()
    {
        var sighting = NewSighting();
        Assert.Equal(VerificationStatus.Submitted, sighting.Status);
    }

    [Fact]
    public void Submitted_CanStartReview()
    {
        var sighting = NewSighting();

        sighting.StartReview();

        Assert.Equal(VerificationStatus.UnderReview, sighting.Status);
    }

    [Fact]
    public void UnderReview_CanBeVerified()
    {
        var sighting = NewSighting();
        sighting.StartReview();

        sighting.Verify();

        Assert.Equal(VerificationStatus.Verified, sighting.Status);
    }

    [Fact]
    public void UnderReview_CanBeDebunked()
    {
        var sighting = NewSighting();
        sighting.StartReview();

        sighting.Debunk();

        Assert.Equal(VerificationStatus.Debunked, sighting.Status);
    }

    [Fact]
    public void Submitted_CannotBeVerifiedDirectly()
    {
        var sighting = NewSighting();

        Assert.Throws<InvalidStateTransitionException>(() => sighting.Verify());
    }

    [Fact]
    public void Submitted_CannotBeDebunkedDirectly()
    {
        var sighting = NewSighting();

        Assert.Throws<InvalidStateTransitionException>(() => sighting.Debunk());
    }

    [Fact]
    public void Verified_CanBeReopenedForReview()
    {
        var sighting = NewSighting();
        sighting.StartReview();
        sighting.Verify();

        sighting.StartReview();

        Assert.Equal(VerificationStatus.UnderReview, sighting.Status);
    }

    [Fact]
    public void IllegalTransition_CarriesFromAndToOnException()
    {
        var sighting = NewSighting();

        var ex = Assert.Throws<InvalidStateTransitionException>(() => sighting.Verify());

        Assert.Equal(VerificationStatus.Submitted, ex.From);
        Assert.Equal(VerificationStatus.Verified, ex.To);
    }
}