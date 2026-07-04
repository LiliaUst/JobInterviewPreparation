using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.ContentDecks.Persistence;

public class DateTimeOffsetToUtcConverter : ValueConverter<DateTimeOffset, DateTime>
{
    public DateTimeOffsetToUtcConverter()
        : base(
            v => v.UtcDateTime,
            v => new DateTimeOffset(DateTime.SpecifyKind(v, DateTimeKind.Utc)))
    {
    }
}

public class NullableDateTimeOffsetToUtcConverter : ValueConverter<DateTimeOffset?, DateTime?>
{
    public NullableDateTimeOffsetToUtcConverter()
        : base(
            v => v.HasValue ? v.Value.UtcDateTime : (DateTime?)null,
            v => v.HasValue ? new DateTimeOffset(DateTime.SpecifyKind(v.Value, DateTimeKind.Utc)) : (DateTimeOffset?)null)
    {
    }
}
