using Microsoft.EntityFrameworkCore;
using PizzaStore.Data;
using PizzaStore.Models;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    {
        Title = "PizzaStore API",
        Description = "Making the Pizzas you love",
        Version = "v1" 
    });
});

// Add In-Memory Database
builder.Services.AddDbContext<PizzaDb>(options => 
    options.UseInMemoryDatabase("pizzas"));

var app = builder.Build();

// Configure Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PizzaStore API V1");
    });
}

// API Endpoints

// GET all pizzas
app.MapGet("/pizzas", async (PizzaDb db) => 
    await db.Pizzas.ToListAsync());

// GET pizza by id
app.MapGet("/pizza/{id}", async (PizzaDb db, int id) => 
    await db.Pizzas.FindAsync(id));

// CREATE new pizza
app.MapPost("/pizza", async (PizzaDb db, Pizza pizza) => 
{
    await db.Pizzas.AddAsync(pizza);
    await db.SaveChangesAsync();
    return Results.Created($"/pizza/{pizza.Id}", pizza);
});

// UPDATE pizza
app.MapPut("/pizza/{id}", async (PizzaDb db, Pizza updatePizza, int id) => 
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null) return Results.NotFound();
    
    pizza.Name = updatePizza.Name;
    pizza.Description = updatePizza.Description;
    
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// DELETE pizza
app.MapDelete("/pizza/{id}", async (PizzaDb db, int id) => 
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null) return Results.NotFound();
    
    db.Pizzas.Remove(pizza);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();