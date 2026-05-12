using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ClinicalTools.Commands;

public sealed record CreateJournalEntryCommand(
    string TextContent,
    string? AudioFileUrl,
    MoodType SelfTaggedMood)
    : IRequest<Guid>;
