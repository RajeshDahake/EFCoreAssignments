using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //-----------------------------------
        // Author -> Book (1-to-Many)
        //-----------------------------------

        modelBuilder.Entity<Book>()
            .HasOne(x => x.Author)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        //-----------------------------------
        // Book -> Genre (Many-to-Many)
        //-----------------------------------

        modelBuilder.Entity<Book>()
            .HasMany(x => x.Genres)
            .WithMany(x => x.Books);

        //-----------------------------------
        // Unique ISBN
        //-----------------------------------

        modelBuilder.Entity<Book>()
            .HasIndex(x => x.ISBN)
            .IsUnique();

        //-----------------------------------
        // Seed Genres
        //-----------------------------------

        modelBuilder.Entity<Genre>().HasData(
            new Genre
            {
                Id = 1,
                Name = "Programming"
            },
            new Genre
            {
                Id = 2,
                Name = "Technology"
            });
    }
}
