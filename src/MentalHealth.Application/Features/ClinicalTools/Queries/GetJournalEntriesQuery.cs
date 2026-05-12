using MediatR;

namespace MentalHealth.Application.Features.ClinicalTools.Queries;

public sealed record GetJournalEntriesQuery : IRequest<IReadOnlyList<JournalEntryItemDto>>;

public sealed class JournalEntryItemDto
{
    public Guid Id { get; set; }
    public string TextContent { get; set; } = string.Empty;
    public string? AudioFileUrl { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string SelfTaggedMood { get; set; } = string.Empty;
    public string AiRiskLevel { get; set; } = string.Empty;
    public string? AiSummary { get; set; }
}
