using MediatR;
using MentalHealth.Application.Features.Auth.Commands;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.Auth.Handlers;

public sealed class RegisterUserCommandHandler(IIdentityAuthService identityAuthService)
    : IRequestHandler<RegisterUserCommand, AuthTokenResponse>
{
    public async Task<AuthTokenResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var result = await identityAuthService.RegisterAsync(
            new RegisterAccountParameters(
                request.Email,
                request.Password,
                request.FullName,
                request.Role,
                request.WalletCurrency,
                request.ProfessionalType,
                request.ProfessionalHourlyRate,
                request.ProfessionalHourlyRateCurrency),
            cancellationToken);

        if (!result.Succeeded || result.Token is null || result.UserId is null)
            throw new InvalidOperationException(string.Join("; ", result.Errors));

        return new AuthTokenResponse(result.UserId.Value, result.Token, result.Roles);
    }
}
