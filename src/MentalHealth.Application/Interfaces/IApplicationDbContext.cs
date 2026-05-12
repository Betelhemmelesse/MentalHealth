using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Application.Interfaces;

public interface IApplicationDbContext : IUnitOfWork
{
    DbSet<Patient> Patients { get; }
    DbSet<Professional> Professionals { get; }
    DbSet<Session> Sessions { get; }
    DbSet<Payment> Payments { get; }
    DbSet<MoodLog> MoodLogs { get; }
    DbSet<JournalEntry> JournalEntries { get; }
    DbSet<MedicationPlan> MedicationPlans { get; }
    DbSet<AssessmentResult> AssessmentResults { get; }
    DbSet<ContentItem> ContentItems { get; }
    DbSet<DailyAffirmation> DailyAffirmations { get; }
    DbSet<PositivityChain> PositivityChains { get; }
    DbSet<CommunityGroup> CommunityGroups { get; }

    DbSet<TrustedContact> TrustedContacts { get; }
    DbSet<AvailabilitySlot> AvailabilitySlots { get; }
    DbSet<Review> Reviews { get; }
    DbSet<TrackedSymptom> TrackedSymptoms { get; }
    DbSet<ReminderSchedule> ReminderSchedules { get; }
    DbSet<AdherenceLog> AdherenceLogs { get; }
    DbSet<AnonymousPost> AnonymousPosts { get; }
}
