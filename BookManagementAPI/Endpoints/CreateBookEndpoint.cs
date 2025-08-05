using FastEndpoints;
using BookManagementAPI.Models;
using BookManagementAPI.Services;

namespace BookManagementAPI.Endpoints;

public class CreateBookEndpoint : Endpoint<Book, Book>
{
    private readonly BookService _bookService;
    public CreateBookEndpoint(BookService bookService) { _bookService = bookService; }

    public override void Configure()
    {
        Post("/books");
        AllowAnonymous();
    }

    public override async Task HandleAsync(Book req, CancellationToken ct)
    {
        await _bookService.CreateBookAsync(req);
        await SendCreatedAtAsync<GetBookByIdEndpoint>(new { id = req.Id }, req, cancellation: ct);
    }

    private async Task SendCreatedAtAsync<T>(object value, Book req, CancellationToken cancellation)
    {
        throw new NotImplementedException();
    }
}