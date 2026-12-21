using Enrolly.Shared.Logging.Utils.Exceptions;

namespace Enrolly.Documents.Domain.ValueObjects;

public sealed record AverageGrade
{
    public double Value { get; }
    public AverageGrade(double value)
    {
        if (value is < 2 or > 5)
            throw new DomainException("Средний балл должен быть в диапазоне 2–5.");
        
        Value = Math.Round(value, 2);
    }
}
