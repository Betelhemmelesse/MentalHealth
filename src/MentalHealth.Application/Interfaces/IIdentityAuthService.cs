namespace MentalHealth.Application.Interfaces;

public interface IIdentityAuthService
{
    Task<AuthResult> RegisterAsync(RegisterAccountParameters parameters,
        CancellationToken cancellationToken = default);

    Task<AuthResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
}

public sealed record AuthResult(bool Succeeded, string? Token, Guid? UserId, IReadOnlyList<string> Roles,
    IReadOnlyList<string> Errors);
