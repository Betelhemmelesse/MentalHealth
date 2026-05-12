using Dapper;
using MediatR;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.ClinicalTools.Queries;

public sealed class GetMedicationPlansQueryHandler(ISqlConnectionFactory sqlConnectionFactory, ICurrentUser currentUser)
    : IRequestHandler<GetMedicationPlansQuery, IReadOnlyList<MedicationPlanItemDto>>
{
    public async Task<IReadOnlyList<MedicationPlanItemDto>> Handle(GetMedicationPlansQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new InvalidOperationException("User is not authenticated.");

        const string plansSql = """
                                SELECT
                                    m."Id" AS Id,
                                    m."MedicationName" AS MedicationName,
                                    m."Dosage" AS Dosage
                                FROM medication_plans m
                                INNER JOIN patients p ON p."Id" = m."PatientId"
                                WHERE p."IdentityUserId" = @IdentityUserId
                                ORDER BY m."MedicationName" ASC
                                """;

        const string remindersSql = """
                                    SELECT
                                        r."Id" AS Id,
                                        r."MedicationPlanId" AS MedicationPlanId,
                                        r."ReminderLocalTime" AS LocalTimeOfDay,
                                        r."TargetTimeZoneId" AS TargetTimeZoneId
                                    FROM reminder_schedules r
                                    INNER JOIN medication_plans m ON m."Id" = r."MedicationPlanId"
                                    INNER JOIN patients p ON p."Id" = m."PatientId"
                                    WHERE p."IdentityUserId" = @IdentityUserId
                                    ORDER BY r."ReminderLocalTime" ASC
                                    """;

        using var connection = sqlConnectionFactory.CreateConnection();

        var args = new { IdentityUserId = currentUser.UserId.Value };

        var plans = (await connection.QueryAsync<PlanRow>(new CommandDefinition(plansSql, args,
            cancellationToken: cancellationToken))).ToList();

        var reminders = (await connection.QueryAsync<ReminderRow>(new CommandDefinition(remindersSql, args,
            cancellationToken: cancellationToken))).ToList();

        var remindersByPlan = reminders
            .GroupBy(x => x.MedicationPlanId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<MedicationReminderDto>)g
                .Select(x => new MedicationReminderDto(x.Id, x.LocalTimeOfDay, x.TargetTimeZoneId))
                .ToList());

        return plans
            .Select(p => new MedicationPlanItemDto(
                p.Id,
                p.MedicationName,
                p.Dosage,
                remindersByPlan.GetValueOrDefault(p.Id) ?? []))
            .ToList();
    }

    private sealed record PlanRow(Guid Id, string MedicationName, string Dosage);

    private sealed record ReminderRow(Guid Id, Guid MedicationPlanId, TimeSpan LocalTimeOfDay, string TargetTimeZoneId);
}
