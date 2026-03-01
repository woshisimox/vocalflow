namespace VocalFlow.Core.Asr;

/// <summary>
/// Whisper.cpp 适配器占位。后续接入 native DLL 与 DirectML / CUDA backend。
/// </summary>
public sealed class WhisperCppEngine : IAsrEngine
{
    public Task<AsrResult> TranscribeAsync(ReadOnlyMemory<float> pcm, CancellationToken ct = default)
    {
        // TODO: 调用 whisper.cpp 并返回真实时延统计。
        var result = new AsrResult("[mock] 今天下午三点开跨境项目同步会", TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(120));
        return Task.FromResult(result);
    }
}
