namespace ResearchBible.Library.Domain;

public abstract class AggregateRoot<TId>(TId id) : Entity<TId>(id), IAggregateRoot where TId : Identity
{
    public uint Version { get; protected set; }

    public bool IsNew => Version == 0;
}