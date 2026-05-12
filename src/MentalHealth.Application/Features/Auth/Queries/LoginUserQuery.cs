using MediatR;
using MentalHealth.Application.Features.Auth.Commands;

namespace MentalHealth.Application.Features.Auth.Queries;

public sealed record LoginUserQuery(string Email, string Password) : IRequest<AuthTokenResponse>;
