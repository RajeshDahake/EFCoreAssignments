namespace LibraryManagementSystem.DTOs;

public class AuthorSummaryDto
{
    public string AuthorName { get; set; } = string.Empty;

    public List<BookSummaryDto> Books { get; set; } = new();
}

public class BookSummaryDto
{
    public string Title { get; set; } = string.Empty;

    public List<string> Genres { get; set; } = new();
}
