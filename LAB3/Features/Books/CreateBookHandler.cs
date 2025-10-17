using LAB3.Persistance;
using LAB3.Validators;

namespace LAB3;

public class CreateBookHandler(BookManagementContext context)
{
    public readonly BookManagementContext _context = context;
    private int Counter = 0;

    public async Task<IResult> Handle(CreateBookRequest request)
    {
        var book = new Book(Counter,request.Title,request.Author,request.Year);
        var validator = new CreateBookValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        Counter++;
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        
        return Results.Created($"books/{book.Id}", book);
    }
}