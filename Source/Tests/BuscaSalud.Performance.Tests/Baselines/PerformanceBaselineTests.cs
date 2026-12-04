using System.Diagnostics;
using FluentAssertions;
using Xunit;

namespace BuscaSalud.Performance.Tests.Baselines;

public class PerformanceBaselineTests
{
    private const int MaxGeospatialQueryThresholdMs = 1500; // RNF-01: < 1.5s p95

    [Fact]
    public void GuidVersion7Generation_ShouldMeetHighThroughputBaseline()
    {
        var stopwatch = Stopwatch.StartNew();

        for (var i = 0; i < 10_000; i++)
        {
            _ = Guid.CreateVersion7();
        }

        stopwatch.Stop();
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(MaxGeospatialQueryThresholdMs);
    }
}
