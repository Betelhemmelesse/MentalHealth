using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Queries;

public sealed record GetRandomAffirmationByMoodQuery(MoodType Mood) : IRequest<RandomAffirmationDto?>;

public sealed record RandomAffirmationDto(Guid Id, string TextContent);
