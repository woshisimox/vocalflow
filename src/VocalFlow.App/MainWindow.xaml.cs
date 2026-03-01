using System.Windows;
using System.Windows.Media;
using VocalFlow.Core.Asr;
using VocalFlow.Core.Context;
using VocalFlow.Core.Memory;

namespace VocalFlow.App;

public partial class MainWindow : Window
{
    private readonly PillViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new PillViewModel(
            new AsrRouter(),
            new ContextCoordinator(),
            new UserLexiconStore());
        DataContext = _vm;
    }

    public sealed class PillViewModel
    {
        public string AsrPreview { get; private set; } = "等待语音输入...";
        public double AudioLevel { get; private set; } = 15;
        public Brush StatusBrush { get; private set; } = Brushes.Orange;

        private readonly IAsrEngine _asr;
        private readonly ContextCoordinator _context;
        private readonly UserLexiconStore _lexicon;

        public PillViewModel(IAsrEngine asr, ContextCoordinator context, UserLexiconStore lexicon)
        {
            _asr = asr;
            _context = context;
            _lexicon = lexicon;
        }
    }
}
