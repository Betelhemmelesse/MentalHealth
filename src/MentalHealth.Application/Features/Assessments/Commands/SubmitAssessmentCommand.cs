using MediatR;

namespace MentalHealth.Application.Features.Assessments.Commands;

public sealed record SubmitAssessmentCommand(
    byte StressScore,
    List<string> SelectedSymptoms,
    string? City)
    : IRequest<Guid>;
