using System.Windows;
using KeyTrace.Core.Settings;

namespace KeyTrace.App.Infrastructure;

/// <summary>
/// 界面本地化。C# 侧以中文原文为键查表返回英文；XAML 侧通过切换资源字典
/// （Resources/Strings.*.xaml）让 DynamicResource 自动刷新。
/// </summary>
public static class Loc
{
    public const string Chinese = AppSettings.LanguageChinese;
    public const string English = AppSettings.LanguageEnglish;

    private static readonly Dictionary<string, string> EnglishText = new(StringComparer.Ordinal)
    {
        // 品牌与通用
        ["键迹 KeyTrace"] = "KeyTrace",
        ["正在启动"] = "Starting",
        ["键迹 KeyTrace · v{0} · 数据仅保存在本机"] = "KeyTrace · v{0} · Data stays on this device",
        ["暂无数据"] = "No data yet",
        ["暂无点击"] = "No clicks yet",

        // 启动与异常
        [
            "KeyTrace 无法创建数据目录，程序无法启动。\n\n" +
            "已尝试以下位置：\n{0}\n\n" +
            "可以这样解决：\n" +
            "1. 把程序放到你有写权限的目录（例如桌面）后重试；\n" +
            "2. 设置环境变量 KEYTRACE_HOME 指向一个可写目录；\n" +
            "3. 右键 KeyTrace.exe → 以管理员身份运行。"
        ] =
            "KeyTrace could not create its data directory and cannot start.\n\n" +
            "Tried these locations:\n{0}\n\n" +
            "Things to try:\n" +
            "1. Move the program to a folder you can write to (for example, the Desktop) and try again;\n" +
            "2. Set the KEYTRACE_HOME environment variable to a writable folder;\n" +
            "3. Right-click KeyTrace.exe → Run as administrator.",
        ["KeyTrace 初始化失败：\n\n{0}\n\n详细信息已写入 {1}"] =
            "KeyTrace failed to initialize:\n\n{0}\n\nDetails were written to {1}",
        ["全局键鼠钩子注册失败，当前不会记录任何数据。\n\n常见原因：被安全软件拦截，或当前处于受限的远程会话中。可以尝试以管理员身份运行，或在安全软件中放行 KeyTrace。"] =
            "The global keyboard/mouse hook could not be registered, so no data will be recorded.\n\n" +
            "Common causes: blocked by security software, or running in a restricted remote session. " +
            "Try running as administrator or allowing KeyTrace in your security software.",
        ["键迹遇到了一个未处理的错误，已经记录到日志。\n\n{0}"] =
            "KeyTrace hit an unhandled error. It has been written to the log.\n\n{0}",

        // 主窗口 / 托盘
        ["打开主窗口"] = "Open main window",
        ["打开设置…"] = "Open settings…",
        ["暂停记录"] = "Pause recording",
        ["恢复记录"] = "Resume recording",
        ["退出键迹"] = "Exit KeyTrace",
        ["键迹 KeyTrace\n今日按键 {0} 次\n鼠标 {1} · 点击 {2} 次\n活跃 {3}"] =
            "KeyTrace\n{0} keys today\nMouse {1} · {2} clicks\nActive {3}",
        ["采集未运行"] = "Collection stopped",
        ["已暂停"] = "Paused",
        ["隐私静默中"] = "Privacy pause",
        ["正在记录"] = "Recording",
        ["今日 {0} 次 · {1}"] = "Today {0} keys · {1}",
        ["页面加载失败：{0}"] = "Failed to load page: {0}",

        // 今日概览
        ["今日概览"] = "Overview",
        ["今天敲了多少、移动了多远，一眼看清"] = "See how much you typed and moved today at a glance",
        ["今日按键"] = "Keys today",
        ["鼠标移动"] = "Mouse distance",
        ["鼠标点击"] = "Clicks",
        ["活跃时长"] = "Active time",
        ["每日目标 {0} 次"] = "Daily goal: {0}",
        ["未设置每日目标"] = "No daily goal set",
        ["校准约 {0} DPI"] = "Calibrated ≈ {0} DPI",
        ["左 {0} · 右 {1} · 中 {2}"] = "Left {0} · Right {1} · Middle {2}",
        ["按有输入的分钟累计"] = "Counts minutes with any input",
        ["今天还没有记录，敲几下键盘试试"] = "No data today — try typing a few keys",
        ["最活跃 {0:00}:00 · 峰值 {1} 次"] = "Most active {0:00}:00 · {1} keys",
        ["{0} 天"] = "{0} days",
        ["相当于写完 {0:0.#} 本 20 万字的书"] = "Roughly {0:0.#} books of 200,000 characters",
        ["{0} — {1} · 与上周同期对比"] = "{0} — {1} · vs same period last week",
        ["本周比上周多敲了 {0} 次"] = "You typed {0} more keys than last week",
        ["本周比上周少敲了 {0} 次"] = "You typed {0} fewer keys than last week",
        ["{0} / {1} 次"] = "{0} / {1} keys",
        ["在设置页可以开启每日小目标"] = "You can set a daily goal in Settings",
        ["按键"] = "Keys",
        ["鼠标里程"] = "Mouse distance",
        ["点击"] = "Clicks",
        ["已解锁 {0} / {1}"] = "Unlocked {0} / {1}",

        // 成就
        ["启程"] = "First Steps",
        ["完成第一天的记录"] = "Complete your first day of tracking",
        ["千字日"] = "One Thousand",
        ["单日按键 1,000 次"] = "1,000 keys in a single day",
        ["五千字日"] = "Five Thousand",
        ["单日按键 5,000 次"] = "5,000 keys in a single day",
        ["万字日"] = "Ten Thousand",
        ["单日按键 10,000 次"] = "10,000 keys in a single day",
        ["十万次"] = "One Hundred Thousand",
        ["累计按键 100,000 次"] = "100,000 keys in total",
        ["百万次"] = "One Million",
        ["累计按键 1,000,000 次"] = "1,000,000 keys in total",
        ["十公里"] = "Ten Kilometers",
        ["鼠标累计移动 10 公里"] = "Move your mouse 10 km in total",
        ["千公里"] = "Thousand Kilometers",
        ["鼠标累计移动 1,000 公里"] = "Move your mouse 1,000 km in total",
        ["鼠标马拉松"] = "Mouse Marathon",
        ["单日鼠标移动 10 公里"] = "Move your mouse 10 km in one day",
        ["一周不断"] = "Seven-Day Streak",
        ["连续使用 7 天"] = "Use KeyTrace 7 days in a row",
        ["月度坚持"] = "Monthly Streak",
        ["连续使用 30 天"] = "Use KeyTrace 30 days in a row",
        ["百日"] = "Hundred-Day Streak",
        ["连续使用 100 天"] = "Use KeyTrace 100 days in a row",
        ["夜猫子"] = "Night Owl",
        ["凌晨 0-4 点按键 500 次"] = "500 keys between midnight and 4 AM",
        ["早起鸟"] = "Early Bird",
        ["清晨 5-6 点按键 200 次"] = "200 keys between 5 and 6 AM",
        ["点击狂人"] = "Click Maniac",
        ["单日鼠标点击 2,000 次"] = "2,000 mouse clicks in one day",
        ["打字机"] = "Typewriter",
        ["实时打字速度达到 80 WPM"] = "Reach 80 WPM typing speed",

        // 键盘分析
        ["键盘分析"] = "Keyboard",
        ["只统计按键码，不记录任何字符内容"] = "Counts key codes only — never the characters you type",
        ["峰值 {0}"] = "Peak {0}",
        ["最高：{0}"] = "Top: {0}",
        ["{0} · {1} 次"] = "{0} · {1} times",
        ["{0} 次"] = "{0} times",
        ["{0} · 未使用"] = "{0} · unused",

        // 鼠标分析
        ["鼠标分析"] = "Mouse",
        ["距离按相邻采样点累加，DPI 校准后换算成米"] = "Distance sums adjacent samples and converts to meters after DPI calibration",
        ["当前换算：{0:0.000} 毫米/像素 · 约 {1:0} DPI"] = "Current scale: {0:0.000} mm/pixel · ≈ {1:0} DPI",
        ["左键"] = "Left",
        ["右键"] = "Right",
        ["中键"] = "Middle",
        ["在设置中开启「记录点击热区」后，这里会显示点击分布"] = "Enable \"Record click heatmap\" in Settings to see where you click",
        ["还没有记录到点击位置"] = "No click positions recorded yet",
        ["横向 {0}-{1}% · 纵向 {2}-{3}% · {4} 次"] = "Horizontal {0}-{1}% · Vertical {2}-{3}% · {4} times",
        ["日均 {0}"] = "Daily avg {0}",

        // 时间分析
        ["时间分析"] = "Time",
        ["看看自己什么时候最活跃"] = "See when you're most active",
        ["{0} {1} {2:00}:00 · {3} 次"] = "{0} {1} {2:00}:00 · {3} keys",
        ["本月还没有记录"] = "No records this month yet",
        ["本月合计 {0} 次按键 · 活跃 {1} 天"] = "{0} keys this month · {1} active days",
        ["{0} · {1} 次按键"] = "{0} · {1} keys",
        ["0 次/天"] = "0 keys/day",
        ["{0} 次/天"] = "{0} keys/day",

        // 设置页
        ["设置"] = "Settings",
        ["所有数据只存在本机，随时可以导出或清空"] = "All data stays on this device — export or clear it anytime",
        ["版本 {0}"] = "Version {0}",
        ["已暂停采集，所有输入都不会再被计数。"] = "Collection paused. No input will be counted.",
        ["已恢复采集。"] = "Collection resumed.",
        ["已加入开机自启。"] = "Start with Windows enabled.",
        ["已取消开机自启。"] = "Start with Windows disabled.",
        ["无法修改开机自启。"] = "Unable to change Start with Windows.",
        ["保存设置失败：{0}"] = "Failed to save settings: {0}",
        ["{0:0.###} 毫米/像素"] = "{0:0.###} mm/pixel",
        ["约 {0:0} DPI（等效）"] = "≈ {0:0} DPI (equivalent)",
        ["数据库 {0} KB · {1} 天记录 · 累计 {2} 次按键"] = "Database {0} KB · {1} days recorded · {2} keys total",
        ["无法读取数据库信息"] = "Unable to read database info",
        ["把鼠标沿直线划过 10 厘米后点击「完成校准」"] = "Move the mouse 10 cm in a straight line, then click \"Finish calibration\"",
        ["现在把鼠标沿直线划过 10 厘米（任意方向），然后点「完成校准」"] = "Now move the mouse 10 cm in a straight line (any direction), then click \"Finish calibration\"",
        ["校准中：请划出 10 厘米。"] = "Calibrating: move the mouse 10 cm.",
        ["{0:0} px · {1} 个采样点"] = "{0:0} px · {1} samples",
        ["位移太短，请再划满 10 厘米。"] = "Movement too short. Please move a full 10 cm.",
        ["校准完成：{0:0.###} 毫米/像素（约 {1:0} DPI），历史数据也会按新比例重新换算。"] =
            "Calibration complete: {0:0.###} mm/pixel (≈ {1:0} DPI). History will be recalculated with the new scale.",
        ["已取消校准。"] = "Calibration cancelled.",
        ["已恢复为 96 DPI 的默认换算。"] = "Reset to the default 96 DPI conversion.",
        ["选择导出 CSV 的目录"] = "Choose a folder for CSV export",
        ["已导出 {0} 个 CSV 文件到：{1}"] = "Exported {0} CSV files to: {1}",
        ["导出失败：{0}"] = "Export failed: {0}",
        ["清空数据"] = "Clear data",
        ["将删除本机所有按键、鼠标统计与成就记录，且不可恢复。\n\n确定要继续吗？"] =
            "This will permanently delete all local key, mouse, and achievement records.\n\nContinue?",
        ["已清空所有本地统计数据。"] = "All local statistics cleared.",
        ["清空失败：{0}"] = "Clear failed: {0}",
        ["无法打开目录：{0}"] = "Unable to open folder: {0}",
        ["无法打开链接：{0}"] = "Unable to open link: {0}",
        ["无法打开注册表 Run 键。"] = "Unable to open the registry Run key.",
        ["当前以开发方式运行（dotnet），无法写入自启路径；请使用发布后的 KeyTrace.exe。"] =
            "Running in development mode (dotnet), so the startup path cannot be written; please use a published KeyTrace.exe.",
        ["界面语言已切换，设置已保存。"] = "Interface language changed and saved.",

        // 条目提示
        ["已解锁 · {0}"] = "Unlocked · {0}",
        ["未解锁 · {0}"] = "Locked · {0}",
    };

    private static string _language = Chinese;
    private static bool _initialized;

    public static string Language => _language;

    public static bool IsEnglish => string.Equals(_language, English, StringComparison.Ordinal);

    public static event EventHandler? LanguageChanged;

    /// <summary>设置界面语言；值非法时回退到中文。重复设置同一语言不会触发事件。</summary>
    public static void SetLanguage(string? language)
    {
        var normalized = AppSettings.NormalizeLanguage(language);
        if (_initialized && string.Equals(_language, normalized, StringComparison.Ordinal))
        {
            return;
        }

        _language = normalized;
        _initialized = true;
        ApplyResources(normalized);
        LanguageChanged?.Invoke(null, EventArgs.Empty);
    }

    public static string T(string chinese)
    {
        if (!IsEnglish)
        {
            return chinese;
        }

        return EnglishText.TryGetValue(chinese, out var english) ? english : chinese;
    }

    public static string F(string chineseFormat, params object?[] args)
        => string.Format(System.Globalization.CultureInfo.CurrentCulture, T(chineseFormat), args);

    public static string Pick(string chinese, string english) => IsEnglish ? english : chinese;

    private static void ApplyResources(string language)
    {
        var app = Application.Current;
        if (app is null)
        {
            return;
        }

        var dictionaries = app.Resources.MergedDictionaries;
        var existing = dictionaries.FirstOrDefault(static dictionary =>
            dictionary.Source?.OriginalString.Contains("Strings.", StringComparison.OrdinalIgnoreCase) == true);
        var replacement = new ResourceDictionary
        {
            Source = new Uri(
                $"pack://application:,,,/KeyTrace;component/Resources/Strings.{language}.xaml",
                UriKind.Absolute),
        };

        if (existing is not null)
        {
            var index = dictionaries.IndexOf(existing);
            dictionaries.RemoveAt(index);
            dictionaries.Insert(index, replacement);
        }
        else
        {
            dictionaries.Add(replacement);
        }
    }
}