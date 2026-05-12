using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.BookingAndPayments.Queries;

public sealed class GetProfessionalEarningsQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ICurrentUser currentUser)
    : IRequestHandler<GetProfessionalEarningsQuery, ProfessionalEarningsDto>
{
    public async Task<ProfessionalEarningsDto> Handle(GetProfessionalEarningsQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        const string sql = """
                           SELECT
                               COALESCE(SUM(pay."ProfessionalEarnings_Amount"), 0) AS TotalProfessionalEarnings,
                               MAX(pay."ProfessionalEarnings_Currency") AS Currency,
                               COUNT(*)::int AS PaymentCount
                           FROM payments pay
                           INNER JOIN professionals pr ON pr."Id" = pay."ProfessionalId"
                           WHERE pr."IdentityUserId" = @IdentityUserId
                           """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var command = new CommandDefinition(
            sql,
            new { IdentityUserId = currentUser.UserId.Value },
            cancellationToken: cancellationToken);

        var row = await connection.QuerySingleAsync<ProfessionalEarningsRow>(command);

        return new ProfessionalEarningsDto(
            row.TotalProfessionalEarnings,
            row.Currency ?? "USD",
            row.PaymentCount);
    }

    private sealed record ProfessionalEarningsRow(
        decimal TotalProfessionalEarnings,
        string? Currency,
        int PaymentCount);
}
