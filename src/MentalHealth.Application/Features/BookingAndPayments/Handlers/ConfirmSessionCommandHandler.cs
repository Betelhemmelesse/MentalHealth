using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.BookingAndPayments.Commands;
using MentalHealth.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.BookingAndPayments.Handlers;

public sealed class ConfirmSessionCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<ConfirmSessionCommand>
{
    public async Task Handle(ConfirmSessionCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var session = await db.Sessions.SingleOrDefaultAsync(s => s.Id == request.SessionId, cancellationToken)
                      ?? throw new ResourceNotFoundException($"Session `{request.SessionId}` was not found.");

        var professional = await db.Professionals.SingleOrDefaultAsync(p => p.Id == session.ProfessionalId,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Professional associated with this session was not found.");

        var isAdmin = currentUser.Roles.Contains("Admin", StringComparer.Ordinal);
        if (!isAdmin && professional.IdentityUserId != currentUser.UserId.Value)
            throw new ForbiddenAccessException("Only the assigned professional (or an administrator) can confirm this session.");

        session.Confirm(professional);
        await db.SaveChangesAsync(cancellationToken);
    }
}
