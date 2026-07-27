using Microsoft.EntityFrameworkCore;
using Sarasavi.Library.Domain;

namespace Sarasavi.Library.Infrastructure;

public sealed class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<BookTitle> BookTitles => Set<BookTitle>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<BookAuthor> BookAuthors => Set<BookAuthor>();
    public DbSet<BookCopy> BookCopies => Set<BookCopy>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ClassificationCounter> ClassificationCounters => Set<ClassificationCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UserNumber).HasMaxLength(30).IsRequired().UseCollation("NOCASE");
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.NationalIdentityCardNumber).HasMaxLength(30).IsRequired().UseCollation("NOCASE");
            entity.Property(x => x.Address).HasMaxLength(500).IsRequired();
            entity.HasIndex(x => x.UserNumber).IsUnique();
            entity.HasIndex(x => x.NationalIdentityCardNumber).IsUnique();
        });
        modelBuilder.Entity<BookTitle>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BookNumber).HasMaxLength(5).IsRequired().UseCollation("NOCASE");
            entity.Property(x => x.ClassificationCode).HasMaxLength(1).IsRequired();
            entity.Property(x => x.Title).HasMaxLength(250).IsRequired();
            entity.Property(x => x.Publisher).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Isbn).HasMaxLength(20);
            entity.HasIndex(x => x.BookNumber).IsUnique();
            entity.HasIndex(x => new { x.ClassificationCode, x.SequenceNumber }).IsUnique();
        });
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired().UseCollation("NOCASE");
            entity.HasIndex(x => x.Name).IsUnique();
        });
        modelBuilder.Entity<BookAuthor>(entity =>
        {
            entity.HasKey(x => new { x.BookTitleId, x.AuthorId });
            entity.HasOne(x => x.BookTitle).WithMany(x => x.BookAuthors).HasForeignKey(x => x.BookTitleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Author).WithMany(x => x.BookAuthors).HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<BookCopy>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.AccessionNumber).HasMaxLength(8).IsRequired().UseCollation("NOCASE");
            entity.Property(x => x.ConditionNotes).HasMaxLength(500);
            entity.HasIndex(x => x.AccessionNumber).IsUnique();
            entity.HasIndex(x => new { x.BookTitleId, x.CopyNumber }).IsUnique();
            entity.HasOne(x => x.BookTitle).WithMany(x => x.Copies).HasForeignKey(x => x.BookTitleId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.BookCopyId, x.Status });
            entity.HasOne(x => x.Member).WithMany(x => x.Loans).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.BookCopy).WithMany(x => x.Loans).HasForeignKey(x => x.BookCopyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.BookTitleId, x.Status, x.ReservedAtUtc });
            entity.HasOne(x => x.Member).WithMany(x => x.Reservations).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.BookTitle).WithMany(x => x.Reservations).HasForeignKey(x => x.BookTitleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.FulfilledCopy).WithMany().HasForeignKey(x => x.FulfilledCopyId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ClassificationCounter>(entity =>
        {
            entity.HasKey(x => x.ClassificationCode);
            entity.Property(x => x.ClassificationCode).HasMaxLength(1);
        });
    }
}
