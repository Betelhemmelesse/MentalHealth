namespace MentalHealth.Application.Interfaces;

/// <summary>
/// Backed by HttpContext principal when the API configures authentication.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }

    IReadOnlyList<string> Roles { get; }
}
