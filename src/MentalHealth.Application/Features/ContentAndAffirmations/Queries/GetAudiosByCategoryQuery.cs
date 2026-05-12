using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Queries;

public sealed record GetAudiosByCategoryQuery(AudioCategory Category) : IRequest<IReadOnlyList<AudioContentListDto>>;

public sealed record AudioContentListDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string MediaUrl,
    TimeSpan? Duration);
