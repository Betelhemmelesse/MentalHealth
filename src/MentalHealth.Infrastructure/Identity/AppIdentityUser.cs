using Microsoft.AspNetCore.Identity;

namespace MentalHealth.Infrastructure.Identity;

public sealed class AppIdentityUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
}
