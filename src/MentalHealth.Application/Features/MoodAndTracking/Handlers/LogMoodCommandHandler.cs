using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.MoodAndTracking.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.MoodAndTracking.Handlers;

public sealed class LogMoodCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LogMoodCommand, Guid>
{
    public async Task<Guid> Handle(LogMoodCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var moodLog = MoodLog.Capture(patient.Id, request.Mood, DateTimeOffset.UtcNow);

        await db.MoodLogs.AddAsync(moodLog, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return moodLog.Id;
    }
}
