using GiveAid.Models;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Data;

public class GiveAidDbContext : DbContext
{
    public GiveAidDbContext(DbContextOptions<GiveAidDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<DonationCause> DonationCauses => Set<DonationCause>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationTransaction> DonationTransactions => Set<DonationTransaction>();
    public DbSet<Ngo> Ngos => Set<Ngo>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<ProgrammeCategory> ProgrammeCategories => Set<ProgrammeCategory>();
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<ProgrammeInterest> ProgrammeInterests => Set<ProgrammeInterest>();
    public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
    public DbSet<AboutSection> AboutSections => Set<AboutSection>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<Query> Queries => Set<Query>();
    public DbSet<QueryReply> QueryReplies => Set<QueryReply>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(r => r.Name).IsUnique();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.RoleId);
            entity.HasOne(u => u.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(u => u.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DonationCause>(entity =>
        {
            entity.HasIndex(c => c.Category);
            entity.HasIndex(c => new { c.IsActive, c.IsFeatured });
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.Property(d => d.Amount).HasPrecision(18, 2);
            entity.HasIndex(d => d.Reference).IsUnique();
            entity.HasIndex(d => d.Status);
            entity.HasIndex(d => d.CreatedAt);
            entity.HasOne(d => d.Cause)
                  .WithMany(c => c.Donations)
                  .HasForeignKey(d => d.CauseId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(d => d.User)
                  .WithMany(u => u.Donations)
                  .HasForeignKey(d => d.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DonationTransaction>(entity =>
        {
            entity.HasIndex(t => t.ProviderReference);
            entity.HasOne(t => t.Donation)
                  .WithOne(d => d.Transaction)
                  .HasForeignKey<DonationTransaction>(t => t.DonationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Ngo>(entity =>
        {
            entity.HasIndex(n => n.Name).IsUnique();
        });

        modelBuilder.Entity<ProgrammeCategory>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Programme>(entity =>
        {
            entity.HasIndex(p => p.Status);
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Programmes)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Ngo)
                  .WithMany(n => n.Programmes)
                  .HasForeignKey(p => p.NgoId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProgrammeInterest>(entity =>
        {
            // A member can register interest in a programme only once.
            entity.HasIndex(i => new { i.UserId, i.ProgrammeId }).IsUnique();
            entity.HasOne(i => i.Programme)
                  .WithMany(p => p.Interests)
                  .HasForeignKey(i => i.ProgrammeId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(i => i.User)
                  .WithMany(u => u.ProgrammeInterests)
                  .HasForeignKey(i => i.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GalleryItem>(entity =>
        {
            entity.HasIndex(g => new { g.IsPublished, g.DisplayOrder });
        });

        modelBuilder.Entity<AboutSection>(entity =>
        {
            entity.HasIndex(a => a.DisplayOrder);
        });

        modelBuilder.Entity<Query>(entity =>
        {
            entity.HasIndex(q => q.Status);
            entity.HasOne(q => q.User)
                  .WithMany(u => u.Queries)
                  .HasForeignKey(q => q.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<QueryReply>(entity =>
        {
            entity.HasOne(r => r.Query)
                  .WithMany(q => q.Replies)
                  .HasForeignKey(r => r.QueryId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(r => r.AdminUser)
                  .WithMany()
                  .HasForeignKey(r => r.AdminUserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Invitation>(entity =>
        {
            entity.HasIndex(i => new { i.UserId, i.Status });
            entity.HasOne(i => i.User)
                  .WithMany(u => u.Invitations)
                  .HasForeignKey(i => i.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(a => a.CreatedAt);
            entity.HasIndex(a => a.EntityName);
        });
    }
}
