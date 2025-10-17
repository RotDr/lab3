using LAB3.Persistance;
using Microsoft.VisualBasic;

namespace LAB3;

public class UpdateBookHandler (BookManagementContext context)
{
    private readonly BookManagementContext _context=context;

    public async Task<IResult> Handle(UpdateBookRequest req)
    {

        var book = await _context.Books.FindAsync(req.id);
        if (book is null )
        {
            Console.WriteLine("Book not found");
            return Results.NotFound();
        }
        else
        {
            _context.Remove(book);
            var updatedBook=book with {Author= req.author != null ? req.author : book.Author,
                Title= req.title != null ? req.title : book.Title,
                Year= req.year <= 2025 && req.year >= -2000 && req.year != null ? req.year : book.Year
                };
            _context.Add(updatedBook);
            
            await _context.SaveChangesAsync();
            return Results.NoContent();
        }
    }
    
}