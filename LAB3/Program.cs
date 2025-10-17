using FluentValidation;
using LAB3;
using LAB3.Persistance;
using LAB3.Validators;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<BookManagementContext>(options =>
    options.UseSqlite("Data Source=booksmanagement.db"));
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<GetAllBooksHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookValidator>();
builder.Services.AddScoped<DeleteBookHandler>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookManagementContext>();
    context.Database.EnsureCreated();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseHttpsRedirection();

app.MapPost("/books", async (CreateBookRequest req,CreateBookHandler handler) => await handler.Handle(req));

app.MapGet("/books", async (GetAllBooksHandler handler) => 
    await handler.Handle(new GetAllBooksRequest()));
app.MapDelete("/books/{id:int}", async (int id, DeleteBookHandler handler) =>
    {
        DeleteBookRequest req = new DeleteBookRequest(id);
        await handler.Handle(req);
    }
);
app.MapPut("/books/{id:int}", async (int id, UpdateBookRequest req, UpdateBookHandler handler) =>
{
    if (id != req.id)
    {
        return Results.BadRequest("Ids do not match");
    }

    return await handler.Handle(req);
});
app.Run();
