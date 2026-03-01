using System.Collections.Concurrent;

namespace VocalFlow.Core.Memory;

public sealed class UserLexiconStore
{
    private readonly ConcurrentDictionary<string, int> _terms = new(StringComparer.OrdinalIgnoreCase);

    public void ObserveFinalText(string finalizedText)
    {
        foreach (var token in Tokenize(finalizedText))
        {
            _terms.AddOrUpdate(token, 1, (_, count) => count + 1);
        }
    }

    public IReadOnlyCollection<string> TopTerms(int take = 20)
        => _terms.OrderByDescending(kv => kv.Value)
            .Take(take)
            .Select(kv => kv.Key)
            .ToArray();

    private static IEnumerable<string> Tokenize(string text)
    {
        return text.Split(new[] { ' ', '\r', '\n', '\t', ',', '，', '.', '。', ';', '；', ':', '：' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token.Length >= 2);
    }
}
