using Enrolly.Shared.Logging.Utils.Exceptions;

namespace Enrolly.Documents.Domain.ValueObjects;

public sealed record Speciality
{
    public string Name { get; }
    
    public Speciality(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Специальность обязательна.");
        Name = name.Trim();
    }
}