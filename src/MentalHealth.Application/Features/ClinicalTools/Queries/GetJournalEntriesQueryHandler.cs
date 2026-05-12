using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.ClinicalTools.Queries;

public sealed class GetJournalEntriesQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ICurrentUser currentUser)
    : IRequestHandler<GetJournalEntriesQuery, IReadOnlyList<JournalEntryItemDto>>
{
    public async Task<IReadOnlyList<JournalEntryItemDto>> Handle(GetJournalEntriesQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        const string sql = """
                           SELECT
                               j."Id" AS Id,
                               j."TextContent" AS TextContent,
                               j."AudioFileUrl" AS AudioFileUrl,
                               j."CreatedAtUtc" AS CreatedAtUtc,
                               j."SelfTaggedMood" AS SelfTaggedMood,
                               j."AiRiskLevel" AS AiRiskLevel,
                               j."AiSummary" AS AiSummary
                           FROM journal_entries j
                           INNER JOIN patients p ON p."Id" = j."PatientId"
                           WHERE p."IdentityUserId" = @IdentityUserId
                           ORDER BY j."CreatedAtUtc" DESC
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(sql,
            new { IdentityUserId = currentUser.UserId.Value },
            cancellationToken: cancellationToken);

        var items = await connection.QueryAsync<JournalEntryItemDto>(command);
        return items.AsList();
    }
}
