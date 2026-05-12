using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.Community.Queries;

public sealed class GetPositivityChainQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetPositivityChainQuery, IReadOnlyList<PositivityChainItemDto>>
{
    public async Task<IReadOnlyList<PositivityChainItemDto>> Handle(GetPositivityChainQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT
                               p."Id" AS Id,
                               p."CreatorPatientId" AS CreatorPatientId,
                               p."Message" AS Message,
                               p."CreatedAtUtc" AS CreatedAtUtc
                           FROM positivity_chains p
                           ORDER BY p."CreatedAtUtc" DESC
                           LIMIT 50
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var items = await connection.QueryAsync<PositivityChainItemDto>(command);
        return items.AsList();
    }
}
