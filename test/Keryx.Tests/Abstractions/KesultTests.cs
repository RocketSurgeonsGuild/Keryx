namespace Keryx.Tests.Abstractions;

public class KesultTests
{
    [Test]
    public async Task Holds_The_Case_It_Was_Created_With()
    {
        Kesult<int, string> success = 5;
        Kesult<int, string> failure = "no";

        await Assert.That(success.TryGetValue(out int number)).IsTrue();
        await Assert.That(number).IsEqualTo(5);
        await Assert.That(success.TryGetValue(out string? _)).IsFalse();
        await Assert.That(failure.Value).IsEqualTo("no");
        await Assert.That(failure).IsEqualTo(new Kesult<int, string>("no"));
        await Assert.That(default(Kesult<int, string>).HasValue).IsFalse();
    }

    [Test]
    public async Task Supports_Eight_Failure_Cases()
    {
        var result = new Kesult<int, string, long, byte, char, bool, float, double, decimal>(1m);

        await Assert.That(result.TryGetValue(out decimal value)).IsTrue();
        await Assert.That(value).IsEqualTo(1m);
    }
#if NET11_0_OR_GREATER

    [Test]
    public async Task Is_A_CSharp_Union_On_Net11()
    {
        Kesult<IAsyncEnumerable<int>, string> result = "gone";

        var text = result switch
        {
            IAsyncEnumerable<int> => "stream",
            string failure => failure,
            null => "nothing",
        };

        await Assert.That(text).IsEqualTo("gone");
    }
#endif
}
