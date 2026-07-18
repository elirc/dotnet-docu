using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Common;
using NetDocu.Domain.Documents;
using NetDocu.Domain.Envelopes;
using NetDocu.Infrastructure.Identity;

namespace NetDocu.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, Microsoft.AspNetCore.Identity.IdentityRole<Guid>, Guid>(options), IAppDbContext
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Envelope> Envelopes => Set<Envelope>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("netdocu");
        ConfigureDocument(builder);
        ConfigureEnvelope(builder);
        ConfigureRecipient(builder);
        ConfigureSignatureField(builder);
        ConfigureAudit(builder);
    }

    private static void ConfigureDocument(ModelBuilder builder)
    {
        builder.Entity<Document>(entity =>
        {
            ConfigureAuditable(entity);
            entity.Property(x => x.FileName).HasMaxLength(240).IsRequired();
            entity.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            entity.Property(x => x.StorageKey).HasMaxLength(512).IsRequired();
            entity.Property(x => x.Checksum).HasMaxLength(128).IsRequired();
            entity.HasQueryFilter(x => x.DeletedAt == null);
        });
    }

    private static void ConfigureEnvelope(ModelBuilder builder)
    {
        builder.Entity<Envelope>(entity =>
        {
            ConfigureAuditable(entity);
            entity.Property(x => x.Subject).HasMaxLength(240).IsRequired();
            entity.Property(x => x.Message).HasMaxLength(4000);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            entity.HasQueryFilter(x => x.DeletedAt == null);

            entity.Navigation(x => x.Recipients).UsePropertyAccessMode(PropertyAccessMode.Field);
            entity.Navigation(x => x.Documents).UsePropertyAccessMode(PropertyAccessMode.Field);

            entity.HasMany(x => x.Recipients)
                .WithOne()
                .HasForeignKey("EnvelopeId")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.Documents)
                .WithOne()
                .HasForeignKey(x => x.EnvelopeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EnvelopeDocument>(entity =>
        {
            entity.HasKey(x => new { x.EnvelopeId, x.DocumentId });
            entity.ToTable("EnvelopeDocuments");
        });
    }

    private static void ConfigureRecipient(ModelBuilder builder)
    {
        builder.Entity<Recipient>(entity =>
        {
            ConfigureAuditable(entity);
            entity.Property<Guid>("EnvelopeId");
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            entity.Navigation(x => x.Fields).UsePropertyAccessMode(PropertyAccessMode.Field);
            entity.HasMany(x => x.Fields)
                .WithOne()
                .HasForeignKey(x => x.RecipientId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureSignatureField(ModelBuilder builder)
    {
        builder.Entity<SignatureField>(entity =>
        {
            ConfigureAuditable(entity);
            entity.Property(x => x.Type).HasConversion<string>().HasMaxLength(32);
            entity.Property(x => x.X).HasPrecision(7, 2);
            entity.Property(x => x.Y).HasPrecision(7, 2);
            entity.Property(x => x.Width).HasPrecision(7, 2);
            entity.Property(x => x.Height).HasPrecision(7, 2);
            entity.Property(x => x.Value).HasMaxLength(4000);
        });
    }

    private static void ConfigureAudit(ModelBuilder builder)
    {
        builder.Entity<AuditEvent>(entity =>
        {
            ConfigureAuditable(entity);
            entity.Property(x => x.Action).HasMaxLength(120).IsRequired();
            entity.Property(x => x.ResourceType).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Detail).HasMaxLength(4000);
            entity.Property(x => x.CorrelationId).HasMaxLength(120);
        });
    }

    private static void ConfigureAuditable<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity)
        where TEntity : AuditableEntity
    {
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Version).IsConcurrencyToken();
    }
}
