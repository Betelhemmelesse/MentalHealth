using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Queries;

public sealed class GetRandomAffirmationByMoodQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetRandomAffirmationByMoodQuery, RandomAffirmationDto?>
{
    public async Task<RandomAffirmationDto?> Handle(GetRandomAffirmationByMoodQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT d."Id" AS Id, d."TextContent" AS TextContent
                           FROM daily_affirmations d
                           WHERE d."TargetMood" = @Mood AND d."IsActive" = true
                           ORDER BY RANDOM()
                           LIMIT 1
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new { Mood = request.Mood.ToString() },
            cancellationToken: cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<RandomAffirmationDto>(command);
    }
}
