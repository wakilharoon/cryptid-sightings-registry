namespace CryptidRegistry.Domain.Cryptids;

public class Cryptid
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string? Habitat { get; private set; }

    // For EF only. EF materializes entities through this and sets
    // properties directly via their private setters, bypassing the
    // birth logic in the public constructor. Application code cannot reach this.
    private Cryptid()
    {
    }

    public Cryptid(string name, string description, string? habitat = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A cryptid must have a name.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("A cryptid must have a description.", nameof(description));

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Habitat = habitat;
    }
}
