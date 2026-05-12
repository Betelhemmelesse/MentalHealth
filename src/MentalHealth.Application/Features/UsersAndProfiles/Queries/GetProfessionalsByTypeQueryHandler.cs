using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.UsersAndProfiles.Queries;

public sealed class GetProfessionalsByTypeQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IRequestHandler<GetProfessionalsByTypeQuery, IReadOnlyList<ProfessionalLookupDto>>
{
    public async Task<IReadOnlyList<ProfessionalLookupDto>> Handle(GetProfessionalsByTypeQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT
                               p."Id" AS Id,
                               p."FullName" AS FullName,
                               p."Type" AS Type,
                               p."Bio" AS Bio,
                               p."HourlyRate_Amount" AS HourlyRateAmount,
                               p."HourlyRate_Currency" AS HourlyRateCurrency,
                               p."AverageRating" AS AverageRating,
                               p."IsApprovedByAdmin" AS IsApprovedByAdmin
                           FROM professionals p
                           WHERE p."Type" = @Type
                           ORDER BY p."AverageRating" DESC, p."FullName" ASC
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new { Type = request.Type.ToString() },
            cancellationToken: cancellationToken);

        var rows = await connection.QueryAsync<ProfessionalLookupRow>(command);

        return rows.Select(r =>
                new ProfessionalLookupDto(
                    r.Id,
                    r.FullName,
                    Enum.Parse<MentalHealth.Domain.Enums.ProfessionalType>(r.Type, true),
                    r.Bio,
                    r.HourlyRateAmount,
                    r.HourlyRateCurrency,
                    r.AverageRating,
                    r.IsApprovedByAdmin))
            .ToList();
    }

    private sealed record ProfessionalLookupRow(
        Guid Id,
        string FullName,
        string Type,
        string? Bio,
        decimal HourlyRateAmount,
        string HourlyRateCurrency,
        decimal AverageRating,
        bool IsApprovedByAdmin);
}
