using FastEndpoints;
using BookManagementAPI.Models;
using BookManagementAPI.Services;

namespace BookManagementAPI.Endpoints;

public class GetBookByIdEndpoint : Endpoint<GetBookByIdEndpoint.Request, Book>
{
    public class Request { public int Id { get; set; } }
    private readonly BookService _bookService;
    public GetBookByIdEndpoint(BookService bookService) { _bookService = bookService; }

    public override void Configure()
    {
        Get("/books/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var book = await _bookService.GetBookByIdAsync(req.Id);
        if (book is null)
            await SendNotFoundAsync(ct);
        else
            await SendAsync(book, cancellation: ct);
    }
}