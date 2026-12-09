namespace Gerador.Mega.Sena.Application.Abstractions;

/// <summary>
/// Persists and restores user preferences between application sessions.
/// </summary>
internal interface IUserSettingsStore
{
    UserSettings Load();

    void Save(UserSettings settings);
}

/// <summary>
/// Snapshot of UI preferences remembered across launches.
/// </summary>
internal sealed class UserSettings
{
    public string LanguageCode { get; set; } = "pt";

    public string? GameId { get; set; }

    public int? PicksPerPlay { get; set; }

    public int PlayCount { get; set; } = 5;

    public string? SpecialPick { get; set; }

    /// <summary>
    /// Visual theme identifier. Reserved for upcoming dark-mode support (`light` | `dark`).
    /// </summary>
    public string Theme { get; set; } = "light";
}
