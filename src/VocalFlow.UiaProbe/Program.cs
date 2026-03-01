using System.Windows.Automation;

namespace VocalFlow.UiaProbe;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("VocalFlow UIA Probe: 尝试读取焦点元素 ValuePattern 文本（模拟光标前文）");

        var focused = AutomationElement.FocusedElement;
        if (focused is null)
        {
            Console.WriteLine("未找到焦点元素。");
            return;
        }

        if (focused.TryGetCurrentPattern(ValuePattern.Pattern, out var patternObj) && patternObj is ValuePattern valuePattern)
        {
            var value = valuePattern.Current.Value;
            var preview = value.Length <= 500 ? value : value[^500..];
            Console.WriteLine("--- 光标上下文预览(末 500 字) ---");
            Console.WriteLine(preview);
        }
        else
        {
            Console.WriteLine("当前元素不支持 ValuePattern，需要补充 TextPattern / TSF 回退策略。");
        }
    }
}
