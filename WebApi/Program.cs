using WebApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

List<Event> eventList = [
        new Event() { Id = 1, Title = "Sample Event" },
        new Event() { Id = 2, Title = "Dance Party" },
        new Event() { Id = 3, Title = "Christmas Dinner" }
    ];

app.MapGet("/events", () => eventList);

app.MapGet("/events/{id:int}", (int id) =>
{
    var @event = eventList.FirstOrDefault(e => e.Id == id);
    if (@event is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(@event);
});

app.Run();
