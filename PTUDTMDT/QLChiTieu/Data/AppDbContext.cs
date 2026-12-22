using Microsoft.EntityFrameworkCore;
using QLChiTieu.Models;

namespace QLChiTieu.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Amount)
                .IsRequired();

            entity.Property(t => t.Type)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(t => t.Category)
                .HasMaxLength(100);

            entity.Property(t => t.TransactionDate)
                .IsRequired();

            entity.Property(t => t.Note)
                .HasMaxLength(500);

            entity.HasIndex(t => t.TransactionDate);
            entity.HasIndex(t => t.Type);
        });
    }
}
