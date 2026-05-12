using MediatR;
using MentalHealth.Application.Features.ContentAndAffirmations.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Handlers;

public sealed class AddDailyAffirmationCommandHandler(IApplicationDbContext db)
    : IRequestHandler<AddDailyAffirmationCommand, Guid>
{
    public async Task<Guid> Handle(AddDailyAffirmationCommand request, CancellationToken cancellationToken)
    {
        var affirmation = DailyAffirmation.Compose(request.TextContent, request.TargetMood);

        await db.DailyAffirmations.AddAsync(affirmation, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return affirmation.Id;
    }
}
