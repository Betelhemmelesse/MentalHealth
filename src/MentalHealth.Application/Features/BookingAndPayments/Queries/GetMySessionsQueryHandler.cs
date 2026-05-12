using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.BookingAndPayments.Queries;

public sealed class GetMySessionsQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ICurrentUser currentUser)
    : IRequestHandler<GetMySessionsQuery, IReadOnlyList<SessionListItemDto>>
{
    public async Task<IReadOnlyList<SessionListItemDto>> Handle(GetMySessionsQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        const string sql = """
                           SELECT
                               s."Id" AS Id,
                               s."ProfessionalId" AS ProfessionalId,
                               pr."FullName" AS ProfessionalName,
                               s."Schedule_Start" AS ScheduleStart,
                               s."Schedule_End" AS ScheduleEnd,
                               s."Status" AS Status
                           FROM sessions s
                           INNER JOIN patients p ON p."Id" = s."PatientId"
                           INNER JOIN professionals pr ON pr."Id" = s."ProfessionalId"
                           WHERE p."IdentityUserId" = @IdentityUserId
                           ORDER BY s."Schedule_Start" DESC
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new { IdentityUserId = currentUser.UserId.Value },
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<SessionListItemDto>(command);
        return rows.AsList();
    }
}
