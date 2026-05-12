using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Queries;

public sealed class GetAudiosByCategoryQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetAudiosByCategoryQuery, IReadOnlyList<AudioContentListDto>>
{
    public async Task<IReadOnlyList<AudioContentListDto>> Handle(GetAudiosByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT
                               c."Id" AS Id,
                               c."Title" AS Title,
                               c."Description" AS Description,
                               c."Category" AS Category,
                               c."MediaUrl" AS MediaUrl,
                               c."Duration" AS Duration
                           FROM content_items c
                           WHERE c."Category" = @Category AND c."IsActive" = true
                           ORDER BY c."Title" ASC
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new { Category = request.Category.ToString() },
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<AudioContentListDto>(command);
        return rows.AsList();
    }
}
