namespace ResearchBible.Library.Domain;

public interface IAggregateRoot : IEntity
{
    uint Version { get; }
}