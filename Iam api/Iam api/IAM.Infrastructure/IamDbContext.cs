using IAM.Domain.Entities;
using IAM.Domain.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IAM.Infrastructure
{
    public class IamDbContext : DbContext
    {
        public virtual DbSet<AccountStatusType> AccountStatus { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Member> Members { get; set; }
        public virtual DbSet<Domain.Entities.Application> Applications { get; set; }
        public virtual DbSet<UserUniqueIdentifier> UniqueIdentifiers { get; set; }
        public virtual DbSet<UserConsent> UserApplicationConsents { get; set; }
        public virtual DbSet<ConsentVersion> ConsentVersions { get; set; }

        [Obsolete("For Entity Framework Only", true)]
        public IamDbContext()
        {
        }

        public IamDbContext(DbContextOptions<IamDbContext> options)
            : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureApplicationTable(modelBuilder);
            ConfigureConsentVersionTable(modelBuilder);

            ConfigureUserApplicationConsentTable(modelBuilder);
            ConfigureUserUniqueIdentifierTable(modelBuilder);

            ConfigureMemberTable(modelBuilder);
            ConfigureUserTable(modelBuilder);

            PopulateSeedData(modelBuilder);
        }

        private void ConfigureMemberTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>()
                .HasIndex(e => e.NINumber)
                .IsUnique();

        }

        private void ConfigureUserTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(e => e.IdpObjectId)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Member)
                .WithOne(m => m.User)
                .HasForeignKey<User>(u => u.CustomerNumber);

            modelBuilder.Entity<User>()
                .HasOne(m => m.AccountStatusType)
                .WithMany(u => u.Users)
                .HasForeignKey(m => m.AccountStatusTypeId)
                .OnDelete(DeleteBehavior.Restrict);

        }

        private void ConfigureApplicationTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Domain.Entities.Application>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<Domain.Entities.Application>()
                .HasMany(a => a.ConsentsVersions)
                .WithOne()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Domain.Entities.Application>()
                .HasMany(a => a.UserUniqueIdentifiers)
                .WithOne()
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureConsentVersionTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConsentVersion>()
                .HasOne(c => c.Application)
                .WithMany(a => a.ConsentsVersions)
                .HasForeignKey(c => c.ApplicationId);
        }

        private void ConfigureUserApplicationConsentTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserConsent>()
                .HasOne(uac => uac.ConsentVersion)
                .WithMany(c => c.UserApplicationConsents)
                .HasForeignKey(uac => uac.ConsentVersionId);

            modelBuilder.Entity<UserConsent>()
                .HasOne(uac => uac.User)
                .WithMany(c => c.UserApplicationConsents)
                .HasForeignKey(uac => uac.UserId);

        }

        private void ConfigureUserUniqueIdentifierTable(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserUniqueIdentifier>()
                .HasOne(uui => uui.User)
                .WithMany(u => u.UserUniqueIdentifiers)
                .HasForeignKey(uui => uui.UserId);

            modelBuilder.Entity<UserUniqueIdentifier>()
                .HasOne(uui => uui.Application)
                .WithMany(a => a.UserUniqueIdentifiers)
                .HasForeignKey(uui => uui.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);

        }

        private void PopulateSeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AccountStatusType>().HasData(AccountStatusType.All());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateEntityAuditData();

            return await base.SaveChangesAsync();
        }

        private void UpdateEntityAuditData()
        {
            foreach (var entry in ChangeTracker.Entries<ITimestampPersistenceAudit>())
            {
                AdjustTimestamps(entry);
            }
        }

        private void AdjustTimestamps(EntityEntry<ITimestampPersistenceAudit> entity)
        {
            var localTime = DateTime.Now;

            if (entity.State == EntityState.Added)
            {
                entity.Entity.CreatedTimestamp = localTime;
                entity.Entity.ModifiedTimestamp = localTime;
            }
            else if (entity.State == EntityState.Modified)
            {
                entity.Property(p => p.CreatedTimestamp).IsModified = false;

                entity.Entity.ModifiedTimestamp = localTime;
            }
                
        }
    }
}