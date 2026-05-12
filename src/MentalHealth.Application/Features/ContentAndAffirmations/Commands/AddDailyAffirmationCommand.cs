using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Commands;

public sealed record AddDailyAffirmationCommand(string TextContent, MoodType TargetMood) : IRequest<Guid>;
