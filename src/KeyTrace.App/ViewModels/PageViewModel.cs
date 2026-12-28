using KeyTrace.App.Infrastructure;
using KeyTrace.Core.Stats;

namespace KeyTrace.App.ViewModels;

/// <summary>五个页面的基类。</summary>
public abstract class PageViewModel : ObservableObject
{
    private readonly string _titleSource;
    private readonly string _subtitleSource;
    private string _title;
    private string _subtitle;

    protected PageViewModel(string title, string subtitle, string glyph)
    {
        _titleSource = title;
        _subtitleSource = subtitle;
        _title = Loc.T(title);
        _subtitle = Loc.T(subtitle);
        Glyph = glyph;
    }

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public string Subtitle
    {
        get => _subtitle;
        private set => SetProperty(ref _subtitle, value);
    }

    public string Glyph { get; }

    /// <summary>进入页面时重新加载数据。</summary>
    public virtual Task LoadAsync() => Task.CompletedTask;

    /// <summary>主窗口计时器（约 2 秒一次）推送的在途数据。</summary>
    public virtual void OnLiveTick(TodayLive live)
    {
    }

    /// <summary>界面语言变化时刷新页面标题并通知全部绑定重新取值。</summary>
    public void RefreshLanguage()
    {
        Title = Loc.T(_titleSource);
        Subtitle = Loc.T(_subtitleSource);
        OnLanguageChanged();
        OnPropertyChanged(string.Empty);
    }

    protected virtual void OnLanguageChanged()
    {
    }
}