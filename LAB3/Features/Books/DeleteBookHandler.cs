using LAB3.Persistance;

namespace LAB3;

public class DeleteBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context=context;

    public async Task<IResult> Handle(DeleteBookRequest req)
    {
        Console.WriteLine("Deleting rn");
        var book = await _context.Books.FindAsync(req.id);
        Console.WriteLine("Deleting book");
        if (book is null )
        {
            Console.WriteLine("Book not found");
            return Results.NotFound();
        }
        else
        {
            Console.WriteLine($"Deleted book with id {req.id}, name: {book.Title}");
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Results.NoContent();
            
        }
    }

}