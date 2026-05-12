using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.ClinicalTools.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.ClinicalTools.Handlers;

public sealed class AddMedicationPlanCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<AddMedicationPlanCommand, Guid>
{
    public async Task<Guid> Handle(AddMedicationPlanCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var plan = MedicationPlan.Draft(patient.Id, request.MedicationName, request.Dosage);

        if (request.ReminderLocalTimes is { Count: > 0 })
        {
            foreach (var localTime in request.ReminderLocalTimes)
                plan.AddReminder(localTime, "UTC");
        }

        await db.MedicationPlans.AddAsync(plan, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return plan.Id;
    }
}
