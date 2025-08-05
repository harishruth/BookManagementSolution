using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementAPI.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllBooksAsync(string? author, int? publicationYear)
    {
        var query = _context.Books.AsQueryable();
        if (!string.IsNullOrEmpty(author))
        {
            query = query.Where(b => b.Author.Contains(author));
        }
        if (publicationYear.HasValue)
        {
            query = query.Where(b => b.PublicationYear == publicationYear.Value);
        }
        return await query.ToListAsync();
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task CreateBookAsync(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateBookAsync(int id, Book bookData)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return false;

        book.Title = bookData.Title;
        book.Author = bookData.Author;
        book.PublicationYear = bookData.PublicationYear;
        book.ISBN = bookData.ISBN;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}