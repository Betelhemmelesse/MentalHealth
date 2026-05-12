using MediatR;
using MentalHealth.Application.Features.Auth.Commands;
using MentalHealth.Application.Features.Auth.Queries;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.Auth.Handlers;

public sealed class LoginUserQueryHandler(IIdentityAuthService identityAuthService)
    : IRequestHandler<LoginUserQuery, AuthTokenResponse>
{
    public async Task<AuthTokenResponse> Handle(LoginUserQuery request, CancellationToken cancellationToken)
    {
        var result = await identityAuthService.LoginAsync(request.Email, request.Password, cancellationToken);

        if (!result.Succeeded || result.Token is null || result.UserId is null)
            throw new InvalidOperationException(string.Join("; ", result.Errors));

        return new AuthTokenResponse(result.UserId.Value, result.Token, result.Roles);
    }
}
