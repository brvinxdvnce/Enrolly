using Enrolly.Shared.Logging.Utils.Exceptions;

namespace Enrolly.Documents.Domain.ValueObjects;

public sealed record DocumentNumber
{
    public string Series { get; }
    public string Number { get; }

    public DocumentNumber(string series, string number)
    {
        if (string.IsNullOrWhiteSpace(series))
            throw new DomainException("Серия документа обязательна.");
        
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("Номер документа обязателен.");

        Series = series.Trim();
        Number = number.Trim();
    }

    public override string ToString() => $"{Series} {Number}";
}