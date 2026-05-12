using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Features.Patients.Commands;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.Patients.Handlers;

public sealed class FundWalletCommandHandler(IApplicationDbContext db, ICurrentUser currentUser)
    : IRequestHandler<FundWalletCommand>
{
    public async Task Handle(FundWalletCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        var patient = await db.Patients.SingleOrDefaultAsync(p => p.IdentityUserId == currentUser.UserId.Value,
            cancellationToken)
            ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");

        patient.FundWallet(Money.Create(request.Amount, request.Currency));
        await db.SaveChangesAsync(cancellationToken);
    }
}
