using System.Collections.Concurrent;

namespace VocalFlow.Core.Context;

public sealed class ContextCoordinator
{
    private readonly ConcurrentDictionary<string, AppContextBucket> _appBuckets = new();

    public AppContextBucket ForProcess(string processName)
        => _appBuckets.GetOrAdd(processName, _ => new AppContextBucket());
}

public sealed class AppContextBucket
{
    public string SlidingWindowText { get; private set; } = string.Empty;
    public string GlobalSummary { get; private set; } = string.Empty;
    public DateTimeOffset LastSummaryAt { get; private set; } = DateTimeOffset.MinValue;

    public void UpdateSlidingWindow(string text, int maxChars = 500)
        => SlidingWindowText = text.Length <= maxChars ? text : text[^maxChars..];

    public void UpdateGlobalSummary(string summary)
    {
        GlobalSummary = summary.Length <= 100 ? summary : summary[..100];
        LastSummaryAt = DateTimeOffset.UtcNow;
    }
}
