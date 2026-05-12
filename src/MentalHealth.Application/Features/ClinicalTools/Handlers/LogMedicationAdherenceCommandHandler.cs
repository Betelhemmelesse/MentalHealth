using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.ClinicalTools.Commands;
using MentalHealth.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.ClinicalTools.Handlers;

public sealed class LogMedicationAdherenceCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LogMedicationAdherenceCommand, Guid>
{
    public async Task<Guid> Handle(LogMedicationAdherenceCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var plan = await db.MedicationPlans.SingleOrDefaultAsync(m => m.Id == request.MedicationPlanId,
            cancellationToken)
            ?? throw new ResourceNotFoundException($"Medication plan `{request.MedicationPlanId}` was not found.");

        if (plan.PatientId != patient.Id)
            throw new ForbiddenAccessException("This medication plan does not belong to the current patient.");

        var log = plan.LogAdherence(request.Day, request.Status);
        await db.SaveChangesAsync(cancellationToken);

        return log.Id;
    }
}
