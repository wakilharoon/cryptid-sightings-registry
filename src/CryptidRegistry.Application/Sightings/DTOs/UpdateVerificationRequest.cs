using CryptidRegistry.Domain.Sightings;
using System.ComponentModel.DataAnnotations;

namespace CryptidRegistry.Application.Sightings.DTOs;

public sealed record UpdateVerificationRequest(
    [property: Required]
    VerificationStatus Status);
