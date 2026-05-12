using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.Events;
using MentalHealth.Domain.ValueObjects;

namespace MentalHealth.Domain.Aggregates;

public sealed class Session : AggregateRoot
{
    private Session()
    {
    }

    private Session(Guid id,
        Guid patientId,
        Guid professionalId,
        TimeRange schedule,
        SessionStatus status,
        string? meetingLink,
        string? notes)
        : base(id)
    {
        PatientId = patientId;
        ProfessionalId = professionalId;
        Schedule = schedule;
        Status = status;
        MeetingLink = meetingLink;
        Notes = notes;
    }

    public Guid PatientId { get; private set; }

    public Guid ProfessionalId { get; private set; }

    public TimeRange Schedule { get; private set; } = null!;

    public SessionStatus Status { get; private set; }

    public string? MeetingLink { get; private set; }

    public string? Notes { get; private set; }

    public static Session Create(
        Guid patientId,
        Guid professionalId,
        TimeRange schedule,
        string? meetingLink = null,
        string? notes = null)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        return new Session(
            Guid.NewGuid(),
            patientId,
            professionalId,
            schedule,
            SessionStatus.Pending,
            meetingLink,
            notes);
    }

    /// <summary>
    /// Confirms the session in the name of the assigned professional (must be platform-approved).
    /// </summary>
    public void Confirm(Professional professional)
    {
        ArgumentNullException.ThrowIfNull(professional);

        if (professional.Id != ProfessionalId)
            throw new DomainException("Only the assigned professional can confirm this session.");

        if (!professional.IsApprovedByAdmin)
            throw new DomainException(
                "The professional must be approved by an administrator before confirming sessions.");

        if (Status != SessionStatus.Pending)
            throw new DomainException("Only pending sessions may be confirmed.");

        Status = SessionStatus.Confirmed;
        RaiseDomainEvent(new AppointmentBookedEvent(Id, PatientId, ProfessionalId));
    }

    public void Cancel(string? reason = null)
    {
        if (Status is SessionStatus.Completed or SessionStatus.Cancelled)
            throw new DomainException("Session cannot be cancelled in its current state.");

        Notes = string.IsNullOrWhiteSpace(reason) ? Notes : reason;
        Status = SessionStatus.Cancelled;
    }

    public void CompleteSession()
    {
        if (Status != SessionStatus.Confirmed)
            throw new DomainException("Only confirmed sessions can be completed.");

        Status = SessionStatus.Completed;
        RaiseDomainEvent(new SessionCompletedEvent(Id));
    }
}
