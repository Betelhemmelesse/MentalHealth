using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.MoodAndTracking.Commands;

public sealed record LogMoodCommand(MoodType Mood) : IRequest<Guid>;
