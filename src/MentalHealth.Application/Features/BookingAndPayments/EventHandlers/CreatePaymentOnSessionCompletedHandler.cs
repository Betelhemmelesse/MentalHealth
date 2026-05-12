using MediatR;
using MentalHealth.Application.Features.BookingAndPayments.Notifications;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Features.BookingAndPayments.EventHandlers;

/// <summary>
/// Rehydrates aggregates, derives billable totals from VO-backed scheduling, persists <see cref="Payment"/> with domain-enforced splits, and settles the patient's wallet atomically alongside the session mutation.
/// </summary>
public sealed class CreatePaymentOnSessionCompletedHandler(IApplicationDbContext db)
    : INotificationHandler<SessionCompletedNotification>
{
    private readonly IApplicationDbContext _db = db;

    public async Task Handle(SessionCompletedNotification notification, CancellationToken cancellationToken)
    {
        if (await _db.Payments.AnyAsync(p => p.SessionId == notification.SessionId, cancellationToken))
            return;

        var session = await _db.Sessions.SingleOrDefaultAsync(s => s.Id == notification.SessionId,
            cancellationToken);

        if (session is null)
            return;

        if (session.Status != SessionStatus.Completed)
            throw new InvalidOperationException("Session must be Completed before emitting payment artifacts.");

        var professional = await _db.Professionals.SingleOrDefaultAsync(p => p.Id == session.ProfessionalId,
            cancellationToken)
            ?? throw new InvalidOperationException("Professional associated with session was not found.");

        var patient =
            await _db.Patients.SingleOrDefaultAsync(p => p.Id == session.PatientId, cancellationToken)
            ?? throw new InvalidOperationException("Patient associated with session was not found.");

        var hours = session.Schedule.BillableHours;
        var totalAmountMoney = Money.Create(decimal.Round(professional.HourlyRate.Amount * hours, 2,
                MidpointRounding.AwayFromZero),
            professional.HourlyRate.Currency);

        patient.ChargeWallet(totalAmountMoney);

        var payment = Payment.CreateForCompletedSession(
            notification.SessionId,
            session.PatientId,
            session.ProfessionalId,
            totalAmountMoney);

        await _db.Payments.AddAsync(payment, cancellationToken);
    }
}
