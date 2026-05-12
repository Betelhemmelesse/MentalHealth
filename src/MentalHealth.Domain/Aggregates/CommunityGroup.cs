using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;

namespace MentalHealth.Domain.Aggregates;

public sealed class CommunityGroup : AggregateRoot
{
#pragma warning disable CS8618
    private CommunityGroup()
    {
    }
#pragma warning restore CS8618

    private CommunityGroup(Guid id,
        string topic,
        string description)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
        Topic = topic;
        Description = description;
    }

    public string Topic { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public List<AnonymousPost> AnonymousPosts { get; private set; } = [];

    public static CommunityGroup Host(string topic, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        return new CommunityGroup(Guid.NewGuid(), topic, description);
    }

    public AnonymousPost SharePost(Guid authoringPatientId, string content)
    {
        var anonymous = AnonymousPost.Compose(Id, authoringPatientId, content);
        AnonymousPosts.Add(anonymous);
        return anonymous;
    }

    public void UpdateDescriptor(string topic, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(topic);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        Topic = topic;
        Description = description;
    }
}
