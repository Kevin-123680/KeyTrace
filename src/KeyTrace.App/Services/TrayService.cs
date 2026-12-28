using System.Windows.Controls;
using H.NotifyIcon;
using KeyTrace.App.Infrastructure;

namespace KeyTrace.App.Services;

/// <summary>系统托盘图标：左键打开主窗口，右键菜单含暂停 / 打开 / 退出。</summary>
public sealed class TrayService : IDisposable
{
    private readonly TaskbarIcon _icon;
    private readonly MenuItem _openItem;
    private readonly MenuItem _settingsItem;
    private readonly MenuItem _pauseItem;
    private readonly MenuItem _exitItem;
    private bool _disposed;

    public TrayService(Action showWindow, Action togglePause, Action showSettings, Action exit)
    {
        ArgumentNullException.ThrowIfNull(showWindow);
        ArgumentNullException.ThrowIfNull(togglePause);

        var menu = new ContextMenu();

        _openItem = new MenuItem { Header = Loc.T("打开主窗口") };
        _openItem.Click += (_, _) => showWindow();
        menu.Items.Add(_openItem);

        _settingsItem = new MenuItem { Header = Loc.T("打开设置…") };
        _settingsItem.Click += (_, _) => showSettings();
        menu.Items.Add(_settingsItem);

        menu.Items.Add(new Separator());

        _pauseItem = new MenuItem { Header = Loc.T("暂停记录") };
        _pauseItem.Click += (_, _) => togglePause();
        menu.Items.Add(_pauseItem);

        menu.Items.Add(new Separator());

        _exitItem = new MenuItem { Header = Loc.T("退出键迹") };
        _exitItem.Click += (_, _) => exit();
        menu.Items.Add(_exitItem);

        _icon = new TaskbarIcon
        {
            IconSource = IconLoader.Load(),
            ToolTipText = Loc.T("键迹 KeyTrace"),
            ContextMenu = menu,
            LeftClickCommand = new RelayCommand(showWindow),
            NoLeftClickDelay = true,
        };

        // 某些精简/虚拟机环境不支持 Efficiency Mode（SetProcessQualityOfServiceLevel 会抛
        // COMException 0x80070001），关掉它让托盘图标回归最基本的实现。
        _icon.ForceCreate(enablesEfficiencyMode: false);
    }

    public void SetTooltip(string text)
    {
        if (_disposed)
        {
            return;
        }

        _icon.ToolTipText = text;
    }

    public void SetPaused(bool paused)
    {
        if (_disposed)
        {
            return;
        }

        _pauseItem.Header = paused ? Loc.T("恢复记录") : Loc.T("暂停记录");
    }

    /// <summary>界面语言切换后刷新托盘菜单文字。</summary>
    public void ApplyLanguage(bool paused)
    {
        if (_disposed)
        {
            return;
        }

        _openItem.Header = Loc.T("打开主窗口");
        _settingsItem.Header = Loc.T("打开设置…");
        _exitItem.Header = Loc.T("退出键迹");
        _icon.ToolTipText = Loc.T("键迹 KeyTrace");
        SetPaused(paused);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _icon.Dispose();
    }
}
