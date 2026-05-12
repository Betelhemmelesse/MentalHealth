using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Commands;

public sealed record AddContentItemCommand(
    string Title,
    string Description,
    AudioCategory Category,
    string MediaUrl,
    TimeSpan? Duration)
    : IRequest<Guid>;
