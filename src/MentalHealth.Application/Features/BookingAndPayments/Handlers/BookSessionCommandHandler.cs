using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.BookingAndPayments.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Common;
using MentalHealth.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.BookingAndPayments.Handlers;

public sealed class BookSessionCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<BookSessionCommand, Guid>
{
    public async Task<Guid> Handle(BookSessionCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var professional = await db.Professionals
            .Include(p => p.AvailabilitySlots)
            .SingleOrDefaultAsync(p => p.Id == request.ProfessionalId, cancellationToken)
            ?? throw new ResourceNotFoundException($"Professional `{request.ProfessionalId}` was not found.");

        if (!professional.IsApprovedByAdmin)
            throw new DomainException("This professional is not yet approved for bookings.");

        var requestedRange = TimeRange.Create(request.Start, request.End);

        if (!professional.CanAccommodate(requestedRange))
            throw new DomainException("The professional has no availability that fully covers the requested window.");

        var slot = professional.AvailabilitySlots
            .FirstOrDefault(s => !s.IsBooked && s.Slot.FullyContains(requestedRange))
            ?? throw new DomainException("No unbooked availability slot fully covers the requested window.");

        slot.Reserve();

        var session = Session.Create(patient.Id, professional.Id, requestedRange);
        await db.Sessions.AddAsync(session, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return session.Id;
    }
}
