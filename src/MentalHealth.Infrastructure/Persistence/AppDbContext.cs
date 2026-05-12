using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Aggregates;
using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;
using MentalHealth.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MentalHealth.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventsDispatcher domainEventsDispatcher)
    : IdentityDbContext<AppIdentityUser, IdentityRole<Guid>, Guid>(options), IApplicationDbContext
{
    private readonly IDomainEventsDispatcher _domainEventsDispatcher = domainEventsDispatcher;

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Professional> Professionals => Set<Professional>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<MoodLog> MoodLogs => Set<MoodLog>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<MedicationPlan> MedicationPlans => Set<MedicationPlan>();
    public DbSet<AssessmentResult> AssessmentResults => Set<AssessmentResult>();
    public DbSet<ContentItem> ContentItems => Set<ContentItem>();
    public DbSet<DailyAffirmation> DailyAffirmations => Set<DailyAffirmation>();
    public DbSet<PositivityChain> PositivityChains => Set<PositivityChain>();
    public DbSet<CommunityGroup> CommunityGroups => Set<CommunityGroup>();
    public DbSet<TrustedContact> TrustedContacts => Set<TrustedContact>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<TrackedSymptom> TrackedSymptoms => Set<TrackedSymptom>();
    public DbSet<ReminderSchedule> ReminderSchedules => Set<ReminderSchedule>();
    public DbSet<AdherenceLog> AdherenceLogs => Set<AdherenceLog>();
    public DbSet<AnonymousPost> AnonymousPosts => Set<AnonymousPost>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<AppIdentityUser>(entity =>
        {
            entity.ToTable("identity_users");
            entity.Property(u => u.FullName).HasMaxLength(200);
        });

        modelBuilder.Entity<IdentityRole<Guid>>(entity => entity.ToTable("identity_roles"));
        modelBuilder.Entity<IdentityUserRole<Guid>>(entity => entity.ToTable("identity_user_roles"));
        modelBuilder.Entity<IdentityUserClaim<Guid>>(entity => entity.ToTable("identity_user_claims"));
        modelBuilder.Entity<IdentityUserLogin<Guid>>(entity => entity.ToTable("identity_user_logins"));
        modelBuilder.Entity<IdentityRoleClaim<Guid>>(entity => entity.ToTable("identity_role_claims"));
        modelBuilder.Entity<IdentityUserToken<Guid>>(entity => entity.ToTable("identity_user_tokens"));
    }

    public override int SaveChanges() => SaveChangesAsync(CancellationToken.None).GetAwaiter().GetResult();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.DetectChanges();
        await DispatchDomainEventsAsync(cancellationToken).ConfigureAwait(false);
        return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .Select(e => e.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();

        foreach (var aggregate in aggregates)
        {
            var domainEvents = aggregate.DomainEvents.ToList();
            if (domainEvents.Count == 0) continue;

            await _domainEventsDispatcher.DispatchAsync(domainEvents, cancellationToken).ConfigureAwait(false);
            aggregate.ClearDomainEvents();
        }
    }
}
