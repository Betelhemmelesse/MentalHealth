using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.Community.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.Community.Handlers;

public sealed class AddPositivityChainMessageCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<AddPositivityChainMessageCommand, Guid>
{
    public async Task<Guid> Handle(AddPositivityChainMessageCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        var chain = PositivityChain.Link(patient.Id, request.Message);
        await db.PositivityChains.AddAsync(chain, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return chain.Id;
    }
}
