namespace VocalFlow.Core.Asr;

public interface IAsrEngine
{
    Task<AsrResult> TranscribeAsync(ReadOnlyMemory<float> pcm, CancellationToken ct = default);
}

public sealed record AsrResult(string RawText, TimeSpan AudioDuration, TimeSpan ProcessingLatency);
