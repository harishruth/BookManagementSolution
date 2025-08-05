using FastEndpoints;
using BookManagementAPI.Models;
using BookManagementAPI.Services;

namespace BookManagementAPI.Endpoints;

public class UpdateBookEndpoint : Endpoint<Book>
{
    private readonly BookService _bookService;
    public UpdateBookEndpoint(BookService bookService) { _bookService = bookService; }

    public override void Configure()
    {
        Put("/books/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Book req, CancellationToken ct)
    {
        var updated = await _bookService.UpdateBookAsync(req.Id, req);
        if (!updated)
            await SendNotFoundAsync(ct);
        else
            await SendNoContentAsync(ct);
    }
}