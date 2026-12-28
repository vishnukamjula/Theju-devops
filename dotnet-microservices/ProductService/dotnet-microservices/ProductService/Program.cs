var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Welcome to Product Microservice!");

app.MapGet("/products", () => new[]
{
    new { Id = 1, Name = "Laptop", Price = 50000 },
    new { Id = 2, Name = "Mobile", Price = 20000 },
    new { Id = 3, Name = "Keyboard", Price = 1500 }
});

app.Run();
