using System.Text.Json;
using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MentalHealth.Infrastructure.Persistence.Configurations;

public sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("patients");
        builder.Property(p => p.FullName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.IdentityUserId).IsRequired();

        ValueObjectConfigurationExtensions.ConfigureMoney(builder.OwnsOne(p => p.WalletBalance),
            nameof(Patient.WalletBalance));
        ValueObjectConfigurationExtensions.ConfigurePreferences(builder.OwnsOne(p => p.Preferences));

        builder.HasMany(p => p.TrustedContacts)
            .WithOne()
            .HasForeignKey(t => t.PatientId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ProfessionalConfiguration : IEntityTypeConfiguration<Professional>
{
    public void Configure(EntityTypeBuilder<Professional> builder)
    {
        builder.ToTable("professionals");
        builder.Property(p => p.FullName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Type).HasConversion<string>().HasMaxLength(64);
        builder.Property(p => p.AverageRating).HasPrecision(4, 2);
        builder.Property(p => p.IdentityUserId).IsRequired();

        ValueObjectConfigurationExtensions.ConfigureMoney(builder.OwnsOne(p => p.HourlyRate),
            nameof(Professional.HourlyRate));

        builder.HasMany(p => p.AvailabilitySlots)
            .WithOne()
            .HasForeignKey(s => s.ProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Reviews)
            .WithOne()
            .HasForeignKey(r => r.ProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(s => s.MeetingLink).HasMaxLength(1024);
        builder.Property(s => s.Notes).HasMaxLength(4000);

        builder.OwnsOne(s => s.Schedule, schedule =>
        {
            schedule.Property(r => r.Start).HasColumnName("Schedule_Start");
            schedule.Property(r => r.End).HasColumnName("Schedule_End");
        });
    }
}

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.Property(p => p.ProcessedAtUtc).IsRequired();

        ValueObjectConfigurationExtensions.ConfigureMoney(builder.OwnsOne(p => p.TotalAmount),
            nameof(Payment.TotalAmount));
        ValueObjectConfigurationExtensions.ConfigureMoney(builder.OwnsOne(p => p.PlatformFee),
            nameof(Payment.PlatformFee));
        ValueObjectConfigurationExtensions.ConfigureMoney(builder.OwnsOne(p => p.ProfessionalEarnings),
            nameof(Payment.ProfessionalEarnings));

        builder.HasIndex(p => p.SessionId).IsUnique();
    }
}

public sealed class MoodLogConfiguration : IEntityTypeConfiguration<MoodLog>
{
    public void Configure(EntityTypeBuilder<MoodLog> builder)
    {
        builder.ToTable("mood_logs");
        builder.Property(m => m.MoodType).HasConversion<string>().HasMaxLength(32);

        builder.HasMany(m => m.TrackedSymptoms)
            .WithOne()
            .HasForeignKey(t => t.MoodLogId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class TrackedSymptomConfiguration : IEntityTypeConfiguration<TrackedSymptom>
{
    public void Configure(EntityTypeBuilder<TrackedSymptom> builder)
    {
        builder.ToTable("tracked_symptoms");
        builder.Property(t => t.SymptomName).HasMaxLength(200).IsRequired();
    }
}

public sealed class TrustedContactConfiguration : IEntityTypeConfiguration<TrustedContact>
{
    public void Configure(EntityTypeBuilder<TrustedContact> builder)
    {
        builder.ToTable("trusted_contacts");
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.Property(t => t.PhoneNumber).HasMaxLength(48).IsRequired();
        builder.Property(t => t.PatientId).IsRequired();
    }
}

public sealed class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("availability_slots");
        builder.Property(s => s.ProfessionalId).IsRequired();

        builder.OwnsOne(s => s.Slot, schedule =>
        {
            schedule.Property(r => r.Start).HasColumnName("Slot_Start");
            schedule.Property(r => r.End).HasColumnName("Slot_End");
        });
    }
}

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("reviews");
        builder.Property(r => r.Score).IsRequired();
        builder.Property(r => r.Comment).HasMaxLength(2000);
        builder.Property(r => r.ProfessionalId).IsRequired();
        builder.Property(r => r.PatientId).IsRequired();
    }
}

public sealed class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("journal_entries");
        builder.Property(j => j.TextContent).HasMaxLength(8000).IsRequired();
        builder.Property(j => j.AudioFileUrl).HasMaxLength(2048);
        builder.Property(j => j.SelfTaggedMood).HasConversion<string>().HasMaxLength(32);
        builder.Property(j => j.AiRiskLevel).HasConversion<string>().HasMaxLength(32);
        builder.Property(j => j.AiSummary).HasMaxLength(4000);
    }
}

public sealed class MedicationPlanConfiguration : IEntityTypeConfiguration<MedicationPlan>
{
    public void Configure(EntityTypeBuilder<MedicationPlan> builder)
    {
        builder.ToTable("medication_plans");
        builder.Property(m => m.MedicationName).HasMaxLength(250).IsRequired();
        builder.Property(m => m.Dosage).HasMaxLength(200).IsRequired();

        builder.HasMany(m => m.ReminderSchedules)
            .WithOne()
            .HasForeignKey(r => r.MedicationPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.AdherenceLogs)
            .WithOne()
            .HasForeignKey(log => log.MedicationPlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ReminderScheduleConfiguration : IEntityTypeConfiguration<ReminderSchedule>
{
    public void Configure(EntityTypeBuilder<ReminderSchedule> builder)
    {
        builder.ToTable("reminder_schedules");
        builder.Property(r => r.MedicationPlanId).IsRequired();
        builder.Property(r => r.LocalTimeOfDay).HasColumnName("ReminderLocalTime");
        builder.Property(r => r.TargetTimeZoneId).HasMaxLength(128).HasDefaultValue("UTC");
    }
}

public sealed class AdherenceLogConfiguration : IEntityTypeConfiguration<AdherenceLog>
{
    public void Configure(EntityTypeBuilder<AdherenceLog> builder)
    {
        builder.ToTable("adherence_logs");
        builder.Property(a => a.MedicationPlanId).IsRequired();
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(a => a.Day);
    }
}

public sealed class AssessmentResultConfiguration : IEntityTypeConfiguration<AssessmentResult>
{
    public void Configure(EntityTypeBuilder<AssessmentResult> builder)
    {
        builder.ToTable("assessment_results");

        var comparerList = new ValueComparer<List<string>>(
            (left, right) => (left ?? new List<string>()).SequenceEqual(right ?? new List<string>()),
            seed => (seed ?? new List<string>()).Aggregate(0, (accumulator, seedValue) =>
                HashCode.Combine(accumulator, seedValue.GetHashCode())),
            seed => (seed ?? new List<string>()).ToList());

        builder.Property(a => a.SelectedSymptoms)
            .HasColumnType("jsonb")
            .HasConversion(
                value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
                raw => JsonSerializer.Deserialize<List<string>>(raw, JsonSerializerOptions.Default) ??
                       new List<string>(),
                comparerList);

        builder.Property(a => a.City).HasMaxLength(200);
        builder.Property(a => a.DerivedBaselineRisk).HasMaxLength(64);
    }
}

public sealed class ContentItemConfiguration : IEntityTypeConfiguration<ContentItem>
{
    public void Configure(EntityTypeBuilder<ContentItem> builder)
    {
        builder.ToTable("content_items");
        builder.Property(c => c.Title).HasMaxLength(300).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(4000).IsRequired();
        builder.Property(c => c.Category).HasConversion<string>().HasMaxLength(64);
        builder.Property(c => c.MediaUrl).HasMaxLength(2048).IsRequired();
    }
}

public sealed class DailyAffirmationConfiguration : IEntityTypeConfiguration<DailyAffirmation>
{
    public void Configure(EntityTypeBuilder<DailyAffirmation> builder)
    {
        builder.ToTable("daily_affirmations");
        builder.Property(d => d.TextContent).HasMaxLength(2000).IsRequired();
        builder.Property(d => d.TargetMood).HasConversion<string>().HasMaxLength(32);
    }
}

public sealed class PositivityChainConfiguration : IEntityTypeConfiguration<PositivityChain>
{
    public void Configure(EntityTypeBuilder<PositivityChain> builder)
    {
        builder.ToTable("positivity_chains");
        builder.Property(p => p.Message).HasMaxLength(2000).IsRequired();
    }
}

public sealed class CommunityGroupConfiguration : IEntityTypeConfiguration<CommunityGroup>
{
    public void Configure(EntityTypeBuilder<CommunityGroup> builder)
    {
        builder.ToTable("community_groups");
        builder.Property(c => c.Topic).HasMaxLength(200).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(4000).IsRequired();

        builder.HasMany(c => c.AnonymousPosts)
            .WithOne()
            .HasForeignKey(p => p.CommunityGroupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class AnonymousPostConfiguration : IEntityTypeConfiguration<AnonymousPost>
{
    public void Configure(EntityTypeBuilder<AnonymousPost> builder)
    {
        builder.ToTable("anonymous_posts");
        builder.Property(p => p.Content).HasMaxLength(4000).IsRequired();
        builder.Property(p => p.CommunityGroupId).IsRequired();
        builder.Property(p => p.AuthorPatientId).IsRequired();
    }
}

internal static class ValueObjectConfigurationExtensions
{
    internal static void ConfigureMoney<TEntity>(OwnedNavigationBuilder<TEntity, Money> money,
        string columnPrefix)
        where TEntity : class
    {
        money.Property(m => m.Amount).HasPrecision(18, 2).HasColumnName($"{columnPrefix}_Amount");
        money.Property(m => m.Currency).HasMaxLength(16).HasColumnName($"{columnPrefix}_Currency");
    }

    internal static void ConfigurePreferences<TEntity>(OwnedNavigationBuilder<TEntity, UserPreferences> prefs)
        where TEntity : class
    {
        prefs.Property(p => p.Language).HasConversion<string>().HasMaxLength(48);
        prefs.Property(p => p.OfflineModeEnabled).HasColumnName("Pref_OfflineMode");
        prefs.Property(p => p.VoiceGuidanceEnabled).HasColumnName("Pref_VoiceGuidance");
    }
}
