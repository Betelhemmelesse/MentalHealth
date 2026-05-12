using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.ClinicalTools.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.ClinicalTools.Handlers;

public sealed class CreateJournalEntryCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<CreateJournalEntryCommand, Guid>
{
    public async Task<Guid> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var entry = JournalEntry.Submit(
            patient.Id,
            request.TextContent,
            request.AudioFileUrl,
            request.SelfTaggedMood);

        await db.JournalEntries.AddAsync(entry, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return entry.Id;
    }
}
