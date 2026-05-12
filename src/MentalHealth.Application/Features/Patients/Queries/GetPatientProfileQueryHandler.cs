using Dapper;
using MediatR;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.Patients.Queries;

public sealed class GetPatientProfileQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ICurrentUser currentUser)
    : IRequestHandler<GetPatientProfileQuery, PatientProfileDto>
{
    public async Task<PatientProfileDto> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        const string sql = """
                           SELECT
                               p."Id" AS Id,
                               p."IdentityUserId" AS IdentityUserId,
                               p."FullName" AS FullName,
                               p."WalletBalance_Amount" AS WalletAmount,
                               p."WalletBalance_Currency" AS WalletCurrency,
                               p."Preferences_Language" AS Language,
                               p."Pref_OfflineMode" AS OfflineModeEnabled,
                               p."Pref_VoiceGuidance" AS VoiceGuidanceEnabled
                           FROM patients p
                           WHERE p."IdentityUserId" = @IdentityUserId
                           LIMIT 1
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(sql, new { IdentityUserId = currentUser.UserId.Value },
            cancellationToken: cancellationToken);

        var item = await connection.QuerySingleOrDefaultAsync<PatientProfileDto>(command);
        return item ?? throw new ResourceNotFoundException("Patient profile was not found for the current user.");
    }
}
