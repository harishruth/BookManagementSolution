using FastEndpoints;
using BookManagementAPI.Models;
using BookManagementAPI.Services;

namespace BookManagementAPI.Endpoints;

public class GetBooksEndpoint : EndpointWithoutRequest<List<Book>>
{
    private readonly BookService _bookService;
    public GetBooksEndpoint(BookService bookService) { _bookService = bookService; }

    public override void Configure()
    {
        Get("/books");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var author = Query<string>("author", isRequired: false);
        var publicationYear = Query<int?>("publicationYear", isRequired: false);
        var books = await _bookService.GetAllBooksAsync(author, publicationYear);
        await SendAsync(books, cancellation: ct);
    }
}