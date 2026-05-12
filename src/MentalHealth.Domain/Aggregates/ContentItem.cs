using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.Aggregates;

public sealed class ContentItem : AggregateRoot
{
#pragma warning disable CS8618
    private ContentItem()
    {
    }
#pragma warning restore CS8618

    private ContentItem(Guid id,
        string title,
        string description,
        AudioCategory category,
        string mediaUrl,
        TimeSpan? duration)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(mediaUrl);

        Title = title;
        Description = description;
        Category = category;
        MediaUrl = mediaUrl;
        Duration = duration;
        IsActive = true;
    }

    public string Title { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public AudioCategory Category { get; private set; }

    public string MediaUrl { get; private set; } = null!;

    public TimeSpan? Duration { get; private set; }

    public bool IsActive { get; private set; }

    public static ContentItem Publish(string title,
        string description,
        AudioCategory category,
        string mediaUrl,
        TimeSpan? duration) =>
        new(Guid.NewGuid(), title, description, category, mediaUrl, duration);

    public void UpdateMetadata(string title, string description, TimeSpan? duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        Title = title;
        Description = description;
        Duration = duration;
    }

    public void ChangeMediaUri(string absoluteUri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(absoluteUri);
        MediaUrl = absoluteUri;
    }

    public void ToggleAvailability(bool enable) =>
        IsActive = enable;

    public void Retire() =>
        IsActive = false;
}
