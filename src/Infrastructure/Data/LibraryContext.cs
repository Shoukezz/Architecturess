using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Events;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class LibraryContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;

    public LibraryContext(DbContextOptions<LibraryContext> options, IDomainEventDispatcher dispatcher) : base(options)
    {
        _dispatcher = dispatcher;
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.ISBN)
                .HasConversion(isbn => isbn.Value, value => ISBN.Create(value))
                .HasMaxLength(20);

            entity.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

            entity.Ignore(b => b.DomainEvents);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.OwnsOne(a => a.Name, name =>
            {
                name.Property(n => n.FirstName).HasMaxLength(100);
                name.Property(n => n.LastName).HasMaxLength(100);
            });

            entity.Ignore(a => a.DomainEvents);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.OwnsOne(m => m.Name, name =>
            {
                name.Property(n => n.FirstName).HasMaxLength(100);
                name.Property(n => n.LastName).HasMaxLength(100);
            });

            entity.Property(m => m.Email)
                .HasConversion(e => e.Value, v => Email.Create(v))
                .HasMaxLength(255);

            entity.Property(m => m.PhoneNumber)
                .HasConversion(p => p.Value, v => PhoneNumber.Create(v))
                .HasMaxLength(20);

            entity.Ignore(m => m.DomainEvents);
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.OwnsOne(l => l.Period, period =>
            {
                period.Property(p => p.StartDate);
                period.Property(p => p.EndDate);
            });

            entity.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            entity.HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId);

            entity.Ignore(l => l.DomainEvents);
        });
    }

    public override int SaveChanges()
    {
        var result = base.SaveChanges();
        DispatchDomainEventsAsync().GetAwaiter().GetResult();
        return result;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(cancellationToken);
        await DispatchDomainEventsAsync(cancellationToken);
        return result;
    }

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken = default)
    {
        var entitiesWithEvents = ChangeTracker
            .Entries<Domain.Common.Entity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();

        var domainEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents).ToList();
        entitiesWithEvents.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            await _dispatcher.PublishAsync(domainEvent, cancellationToken);
        }
    }
}
