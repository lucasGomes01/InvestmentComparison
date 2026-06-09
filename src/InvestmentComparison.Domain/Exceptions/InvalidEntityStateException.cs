namespace InvestmentComparison.Domain.Exceptions;

public class InvalidEntityStateException : DomainException
{
    public string EntityName { get; }
    public string PropertyName { get; }

    public InvalidEntityStateException(string entityName, string propertyName, string message)
        : base($"{entityName}.{propertyName}: {message}")
    {
        EntityName = entityName;
        PropertyName = propertyName;
    }

    public InvalidEntityStateException(string entityName, string message)
        : base($"{entityName}: {message}")
    {
        EntityName = entityName;
        PropertyName = string.Empty;
    }
}
