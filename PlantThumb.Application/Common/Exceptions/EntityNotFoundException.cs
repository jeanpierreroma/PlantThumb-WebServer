namespace PlantThumb.Application.Common.Exceptions;

public class EntityNotFoundException(string entityName, Guid entityId)
    : Exception($"{entityName} with id '{entityId}' was not found.")
{
    public string EntityName { get; } = entityName;
    public Guid EntityId { get; } = entityId;
}
