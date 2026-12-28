using System.Globalization;
using KeyTrace.Core.Settings;
using Xunit;

namespace KeyTrace.Core.Tests;

public class SettingsTests
{
    [Fact]
    public void DefaultLanguage_IsUnsetForFirstLaunchDetection()
    {
        var settings = new AppSettings();

        Assert.Equal(string.Empty, settings.Language);
    }

    [Theory]
    [InlineData("zh-CN", AppSettings.LanguageChinese)]
    [InlineData("zh-TW", AppSettings.LanguageChinese)]
    [InlineData("en-US", AppSettings.LanguageEnglish)]
    [InlineData("fr-FR", AppSettings.LanguageEnglish)]
    [InlineData("ja-JP", AppSettings.LanguageEnglish)]
    public void DetectSystemLanguage_OnlyChineseSystemsUseChinese(string cultureName, string expected)
    {
        Assert.Equal(expected, AppSettings.DetectSystemLanguage(CultureInfo.GetCultureInfo(cultureName)));
    }

    [Theory]
    [InlineData("en-US", AppSettings.LanguageEnglish)]
    [InlineData("en", AppSettings.LanguageEnglish)]
    [InlineData("EN-us", AppSettings.LanguageEnglish)]
    [InlineData("zh-CN", AppSettings.LanguageChinese)]
    [InlineData("fr-FR", AppSettings.LanguageChinese)]
    [InlineData("", AppSettings.LanguageChinese)]
    [InlineData(null, AppSettings.LanguageChinese)]
    public void NormalizeLanguage_FallsBackToSupportedValues(string? input, string expected)
    {
        Assert.Equal(expected, AppSettings.NormalizeLanguage(input));
    }

    [Fact]
    public void Normalize_KeepsUnsetLanguageForDetection()
    {
        var settings = new AppSettings { Language = "   " };

        settings.Normalize();

        Assert.Equal(string.Empty, settings.Language);
    }

    [Fact]
    public void Normalize_ResetsUnsupportedLanguage()
    {
        var settings = new AppSettings { Language = "ja-JP" };

        settings.Normalize();

        Assert.Equal(AppSettings.LanguageChinese, settings.Language);
    }

    [Fact]
    public void JsonStore_LegacySettingsWithoutLanguageStayUnset()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "test-data", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory, "settings.json");
            File.WriteAllText(path, "{\"SchemaVersion\":1}");

            var loaded = new JsonSettingsStore(path).Load();

            Assert.Equal(string.Empty, loaded.Language);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Clone_PreservesLanguage()
    {
        var settings = new AppSettings { Language = AppSettings.LanguageEnglish };

        var clone = settings.Clone();

        Assert.Equal(AppSettings.LanguageEnglish, clone.Language);
        Assert.NotSame(settings, clone);
    }

    [Fact]
    public void JsonStore_RoundTripsLanguage()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "test-data", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory, "settings.json");
            var store = new JsonSettingsStore(path);
            store.Save(new AppSettings { Language = AppSettings.LanguageEnglish });

            var loaded = store.Load();

            Assert.Equal(AppSettings.LanguageEnglish, loaded.Language);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Service_PersistsLanguageChange()
    {
        var store = new MemorySettingsStore();
        var service = new SettingsService(store);
        var changed = 0;
        service.Changed += (_, _) => changed++;

        service.Update(settings => settings.Language = AppSettings.LanguageEnglish);

        Assert.Equal(AppSettings.LanguageEnglish, service.Current.Language);
        Assert.Equal(AppSettings.LanguageEnglish, store.Settings.Language);
        Assert.Equal(1, changed);
    }
}