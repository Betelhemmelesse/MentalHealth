namespace MentalHealth.Application.Interfaces;

/// <summary>
/// JWT signing lives in Infrastructure (ASP.NET Identity + symmetric key). Wired in a later authentication slice.
/// </summary>
public interface IJwtTokenGenerator
{
    string CreateAccessToken(Guid userId, IEnumerable<string> roles);
}
