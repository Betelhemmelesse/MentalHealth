using MediatR;

namespace MentalHealth.Application.Features.Patients.Commands;

public sealed record FundWalletCommand(decimal Amount, string Currency) : IRequest;
