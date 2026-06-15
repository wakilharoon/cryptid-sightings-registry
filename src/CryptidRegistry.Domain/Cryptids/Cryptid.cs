namespace CryptidRegistry.Domain.Cryptids;

public class Cryptid
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string? Habitat { get; private set; }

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
