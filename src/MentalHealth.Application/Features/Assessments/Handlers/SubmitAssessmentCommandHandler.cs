using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.Assessments.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.Assessments.Handlers;

public sealed class SubmitAssessmentCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<SubmitAssessmentCommand, Guid>
{
    public async Task<Guid> Handle(SubmitAssessmentCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var assessment = AssessmentResult.Complete(
            patient.Id,
            request.StressScore,
            request.SelectedSymptoms,
            request.City);

        await db.AssessmentResults.AddAsync(assessment, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return assessment.Id;
    }
}
