namespace Bookstore.Tests.Unit;

/// <summary>Relógio parado numa data, para os testes não dependerem do dia em que rodam.</summary>
public class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
