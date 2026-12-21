using Enrolly.Shared.Logging.Utils.Exceptions;

namespace Enrolly.Documents.Domain.ValueObjects;

public sealed record Qualification
{
    public string Value { get; }
    
    public Qualification(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Квалификация должна быть заполнена.");
        
        Value = value.Trim();
    }
}