using MediatR;
using MentalHealth.Application.Features.ContentAndAffirmations.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Handlers;

public sealed class AddContentItemCommandHandler(IApplicationDbContext db)
    : IRequestHandler<AddContentItemCommand, Guid>
{
    public async Task<Guid> Handle(AddContentItemCommand request, CancellationToken cancellationToken)
    {
        var item = ContentItem.Publish(
            request.Title,
            request.Description,
            request.Category,
            request.MediaUrl,
            request.Duration);

        await db.ContentItems.AddAsync(item, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return item.Id;
    }
}
