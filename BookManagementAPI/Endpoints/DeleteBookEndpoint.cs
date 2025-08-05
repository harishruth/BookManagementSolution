using FastEndpoints;
using BookManagementAPI.Services;

namespace BookManagementAPI.Endpoints;

public class DeleteBookEndpoint : Endpoint<DeleteBookEndpoint.Request>
{
    public class Request { public int Id { get; set; } }
    private readonly BookService _bookService;
    public DeleteBookEndpoint(BookService bookService) { _bookService = bookService; }

    public override void Configure()
    {
        Delete("/books/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Request req, CancellationToken ct)
    {
        var deleted = await _bookService.DeleteBookAsync(req.Id);
        if (!deleted)
            await SendNotFoundAsync(ct);
        else

            await SendNoContentAsync(ct);
    }
}