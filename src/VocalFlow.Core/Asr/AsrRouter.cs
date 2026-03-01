namespace VocalFlow.Core.Asr;

public sealed class AsrRouter : IAsrEngine
{
    private readonly IAsrEngine _inner;

    public AsrRouter(IAsrEngine? preferred = null)
    {
        _inner = preferred ?? new WhisperCppEngine();
    }

    public Task<AsrResult> TranscribeAsync(ReadOnlyMemory<float> pcm, CancellationToken ct = default)
        => _inner.TranscribeAsync(pcm, ct);
}
