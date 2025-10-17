using LAB3.Persistance;
using Microsoft.EntityFrameworkCore;

namespace LAB3;

public class GetAllBooksHandler(BookManagementContext context)
{
    public readonly BookManagementContext _context=context;

    public async Task<IResult> Handle(GetAllBooksRequest request)
    {
        var books = await _context.Books.ToListAsync();
        return Results.Ok(books);
    }
}