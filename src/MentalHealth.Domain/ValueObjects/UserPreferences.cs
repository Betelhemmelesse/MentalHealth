using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.ValueObjects;

public sealed class UserPreferences : IEquatable<UserPreferences>
{
#pragma warning disable CS8618
    private UserPreferences()
    {
    }
#pragma warning restore CS8618

    private UserPreferences(SupportedLanguage language, bool offlineModeEnabled, bool voiceGuidanceEnabled)
    {
        Language = language;
        OfflineModeEnabled = offlineModeEnabled;
        VoiceGuidanceEnabled = voiceGuidanceEnabled;
    }

    public SupportedLanguage Language { get; private set; }

    public bool OfflineModeEnabled { get; private set; }

    public bool VoiceGuidanceEnabled { get; private set; }

    public static UserPreferences Create(
        SupportedLanguage language,
        bool offlineModeEnabled = false,
        bool voiceGuidanceEnabled = true) =>
        new(language, offlineModeEnabled, voiceGuidanceEnabled);

    public bool Equals(UserPreferences? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Language == other.Language &&
               OfflineModeEnabled == other.OfflineModeEnabled &&
               VoiceGuidanceEnabled == other.VoiceGuidanceEnabled;
    }

    public override bool Equals(object? obj) =>
        Equals(obj as UserPreferences);

    public override int GetHashCode() =>
        HashCode.Combine((int)Language, OfflineModeEnabled, VoiceGuidanceEnabled);

    public static bool operator ==(UserPreferences? left, UserPreferences? right) =>
        Equals(left, right);

    public static bool operator !=(UserPreferences? left, UserPreferences? right) =>
        !Equals(left, right);
}
