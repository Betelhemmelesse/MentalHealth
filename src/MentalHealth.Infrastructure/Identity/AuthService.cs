using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace MentalHealth.Infrastructure.Identity;

public sealed class AuthService(
    UserManager<AppIdentityUser> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    IJwtTokenGenerator jwtTokenGenerator,
    IApplicationDbContext db) : IIdentityAuthService
{
    public async Task<AuthResult> RegisterAsync(RegisterAccountParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var normalizedRole = NormalizeRole(parameters.Role);

        if (!await roleManager.RoleExistsAsync(normalizedRole))
        {
            var createRole = await roleManager.CreateAsync(new IdentityRole<Guid>(normalizedRole));
            if (!createRole.Succeeded)
            {
                return new AuthResult(false, null, null, Array.Empty<string>(),
                    createRole.Errors.Select(e => e.Description).ToArray());
            }
        }

        var user = new AppIdentityUser
        {
            Id = Guid.NewGuid(),
            UserName = parameters.Email,
            Email = parameters.Email,
            FullName = parameters.FullName,
            EmailConfirmed = true
        };

        var createUser = await userManager.CreateAsync(user, parameters.Password);

        if (!createUser.Succeeded)
        {
            return new AuthResult(false, null, null, Array.Empty<string>(),
                createUser.Errors.Select(e => e.Description).ToArray());
        }

        var roleResult = await userManager.AddToRoleAsync(user, normalizedRole);
        if (!roleResult.Succeeded)
        {
            return new AuthResult(false, null, null, Array.Empty<string>(),
                roleResult.Errors.Select(e => e.Description).ToArray());
        }

        var walletCurrency = string.IsNullOrWhiteSpace(parameters.WalletCurrency)
            ? "USD"
            : parameters.WalletCurrency.Trim().ToUpperInvariant();

        if (string.Equals(normalizedRole, "Patient", StringComparison.Ordinal))
        {
            var patient = Patient.Register(
                user.Id,
                parameters.FullName,
                Money.Zero(walletCurrency),
                UserPreferences.Create(SupportedLanguage.English));

            await db.Patients.AddAsync(patient, cancellationToken);
        }
        else if (string.Equals(normalizedRole, "Professional", StringComparison.Ordinal))
        {
            var rateCurrency = string.IsNullOrWhiteSpace(parameters.ProfessionalHourlyRateCurrency)
                ? walletCurrency
                : parameters.ProfessionalHourlyRateCurrency.Trim().ToUpperInvariant();

            var professional = Professional.Create(
                user.Id,
                parameters.FullName,
                parameters.ProfessionalType!.Value,
                bio: null,
                Money.Create(parameters.ProfessionalHourlyRate!.Value, rateCurrency));

            await db.Professionals.AddAsync(professional, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtTokenGenerator.CreateAccessToken(user.Id, roles);

        return new AuthResult(true, token, user.Id, roles.ToArray(), Array.Empty<string>());
    }

    public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return new AuthResult(false, null, null, Array.Empty<string>(), ["Invalid credentials."]);

        var passwordValid = await userManager.CheckPasswordAsync(user, password);
        if (!passwordValid)
            return new AuthResult(false, null, null, Array.Empty<string>(), ["Invalid credentials."]);

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtTokenGenerator.CreateAccessToken(user.Id, roles);

        return new AuthResult(true, token, user.Id, roles.ToArray(), Array.Empty<string>());
    }

    private static string NormalizeRole(string role)
    {
        if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase)) return "Admin";
        if (string.Equals(role, "patient", StringComparison.OrdinalIgnoreCase)) return "Patient";
        if (string.Equals(role, "professional", StringComparison.OrdinalIgnoreCase)) return "Professional";

        throw new InvalidOperationException("Role must be one of: Admin, Patient, Professional.");
    }
}
