using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.BookingAndPayments.Commands;
using MentalHealth.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.BookingAndPayments.Handlers;

public sealed class CancelSessionCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<CancelSessionCommand>
{
    public async Task Handle(CancelSessionCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var session = await db.Sessions.SingleOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                      ?? throw new ResourceNotFoundException($"Session `{request.SessionId}` was not found.");

        var isAdmin = currentUser.Roles.Contains("Admin", StringComparer.Ordinal);
        var patientOwnsSession = await db.Patients.AnyAsync(
            p => p.Id == session.PatientId && p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken);
        var professionalOwnsSession = await db.Professionals.AnyAsync(
            p => p.Id == session.ProfessionalId && p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken);

        if (!isAdmin && !patientOwnsSession && !professionalOwnsSession)
            throw new ForbiddenAccessException("Only the session participants or an administrator can cancel this session.");

        session.Cancel(request.Reason);
        await db.SaveChangesAsync(cancellationToken);
    }
}
