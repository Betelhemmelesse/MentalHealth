using MediatR;

namespace MentalHealth.Application.Features.Community.Commands;

public sealed record AddPositivityChainMessageCommand(string Message) : IRequest<Guid>;
