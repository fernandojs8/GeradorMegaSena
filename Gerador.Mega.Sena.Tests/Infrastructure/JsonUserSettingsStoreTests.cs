using Gerador.Mega.Sena.Application.Abstractions;
using Gerador.Mega.Sena.Infrastructure.Settings;

namespace Gerador.Mega.Sena.Tests.Infrastructure;

public sealed class JsonUserSettingsStoreTests
{
    [Fact]
    public void Save_ThenLoad_RoundTripsPreferences()
    {
        string path = Path.Combine(Path.GetTempPath(), $"gerador-settings-{Guid.NewGuid():N}.json");
        var store = new JsonUserSettingsStore(path);

        try
        {
            store.Save(new UserSettings
            {
                LanguageCode = "en",
                GameId = "mega-sena",
                PicksPerPlay = 8,
                PlayCount = 12,
                SpecialPick = null,
                Theme = "light"
            });

            UserSettings loaded = store.Load();

            Assert.Equal("en", loaded.LanguageCode);
            Assert.Equal("mega-sena", loaded.GameId);
            Assert.Equal(8, loaded.PicksPerPlay);
            Assert.Equal(12, loaded.PlayCount);
            Assert.Equal("light", loaded.Theme);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    [Fact]
    public void Load_WhenFileMissing_ReturnsDefaults()
    {
        string path = Path.Combine(Path.GetTempPath(), $"gerador-missing-{Guid.NewGuid():N}.json");
        var store = new JsonUserSettingsStore(path);

        UserSettings loaded = store.Load();

        Assert.Equal("pt", loaded.LanguageCode);
        Assert.Equal(5, loaded.PlayCount);
        Assert.Equal("light", loaded.Theme);
    }
}
