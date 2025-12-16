using LibraryManagementAPI.Data;
using LibraryManagementAPI.Middleware;
using LibraryManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<LibraryDbContext>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<LibraryDbContext>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Pipeline middleware
app.UseLoggingMiddleware();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    context.Books.AddRange(
        new Book { Title = "C# in Depth", Author = "Jon Skeet" },
        new Book { Title = "Clean Code", Author = "Robert Martin" }
    );
    context.SaveChanges();
}

app.Run();
