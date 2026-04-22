using ResearchBible.Library.Domain;

namespace ResearchBible.Library.Exceptions;

public abstract class EntityNotFoundException(string entityTypeName, Identity entityId)
    : LibraryException($"{entityTypeName} with id {entityId} was not found.")
{
    public Identity EntityId { get; } = entityId;
    public string EntityTypeName { get; } = entityTypeName;
}