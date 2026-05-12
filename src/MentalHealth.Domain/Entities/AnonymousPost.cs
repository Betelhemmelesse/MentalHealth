using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Entities;

public sealed class AnonymousPost : Entity
{
#pragma warning disable CS8618
    private AnonymousPost()
    {
    }
#pragma warning restore CS8618

    private AnonymousPost(Guid id,
        Guid communityGroupId,
        Guid authorPatientId,
        string content,
        DateTimeOffset createdAtUtc)
        : base(id)
    {
        CommunityGroupId = communityGroupId;
        AuthorPatientId = authorPatientId;
        Content = content;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid CommunityGroupId { get; private set; }

    public Guid AuthorPatientId { get; private set; }

    public string Content { get; private set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    internal static AnonymousPost Compose(Guid communityGroupId, Guid authorPatientId, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        return new AnonymousPost(Guid.NewGuid(), communityGroupId, authorPatientId, content, DateTimeOffset.UtcNow);
    }
}
