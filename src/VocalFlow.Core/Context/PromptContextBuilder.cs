using VocalFlow.Core.Memory;

namespace VocalFlow.Core.Context;

public sealed class PromptContextBuilder
{
    public string Build(
        string mode,
        string asrRawText,
        AppContextBucket appContext,
        IReadOnlyCollection<string> lexicon)
    {
        var keywords = string.Join(", ", lexicon);
        return $$"""
        你是 VocalFlow 的写作引擎。
        模式: {{mode}}
        当前窗口上下文: {{appContext.SlidingWindowText}}
        全局摘要: {{appContext.GlobalSummary}}
        用户词典(User Lexicon): {{keywords}}
        语音原文: {{asrRawText}}

        请输出可直接上屏的最终文本。
        """;
    }
}
