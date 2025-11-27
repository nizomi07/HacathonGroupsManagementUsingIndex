using Microsoft.EntityFrameworkCore;
using PracticeProject.Entities;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<Group> Groups { get; set; }
    public DbSet<Participant> Participants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Group>()
            .HasIndex(x => x.GroupNick);

        modelBuilder
            .Entity<Participant>()
            .HasIndex(x => x.Email);

        modelBuilder.Entity<Participant>()
            .HasOne(p => p.Group)
            .WithMany(g => g.Participants)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}