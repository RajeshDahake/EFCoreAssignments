using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibraryController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LibraryController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Task 1: Insert Author + 2 Books + Existing Genres in a single SaveChangesAsync() call
    /// </summary>
    [HttpPost("seed")]
    public async Task<IActionResult> SeedAuthor()
    {
        // Fetch existing genres
        var genres = await _context.Genres
            .Where(x => x.Id == 1 || x.Id == 2)
            .ToListAsync();

        // Create new author with books
        var author = new Author
        {
            Name = "Rajesh Dahake",
            Bio = ".NET Developer",
            Books =
            {
                new Book
                {
                    Title = "ASP.NET Core",
                    ISBN = "ISBN1001",
                    PublishedYear = 2026,
                    Genres = genres
                },
                new Book
                {
                    Title = "Entity Framework Core",
                    ISBN = "ISBN1002",
                    PublishedYear = 2026,
                    Genres = genres
                }
            }
        };

        // Add author (this cascades to books and the genre associations)
        _context.Authors.Add(author);

        // Single SaveChangesAsync call
        await _context.SaveChangesAsync();

        return Ok(new { message = "Author created successfully with 2 books and genres" });
    }

    /// <summary>
    /// Task 2: Retrieve author using .Include() and .ThenInclude()
    /// Demonstrates eager loading of related entities
    /// </summary>
    [HttpGet("include")]
    public async Task<IActionResult> GetAuthorUsingInclude()
    {
        var data = await _context.Authors
            .Include(a => a.Books)
                .ThenInclude(b => b.Genres)
            .FirstOrDefaultAsync();

        if (data == null)
        {
            return NotFound(new { message = "No author found" });
        }

        return Ok(data);
    }

    /// <summary>
    /// Task 3: Retrieve author using .Select() with projection into AuthorSummaryDto
    /// Demonstrates lightweight projection to avoid over-fetching
    /// </summary>
    [HttpGet("projection")]
    public async Task<IActionResult> GetAuthorUsingProjection()
    {
        var data = await _context.Authors
            .Select(author =>
                new AuthorSummaryDto
                {
                    AuthorName = author.Name,
                    Books = author.Books
                        .Select(book =>
                            new BookSummaryDto
                            {
                                Title = book.Title,
                                Genres = book.Genres
                                    .Select(x => x.Name)
                                    .ToList()
                            })
                        .ToList()
                })
            .ToListAsync();

        if (!data.Any())
        {
            return NotFound(new { message = "No authors found" });
        }

        return Ok(data);
    }
}
