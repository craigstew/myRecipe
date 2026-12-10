var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<ICategoryRecipeRepository, CategoryRecipeRepository>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration.GetConnectionString("RECIPEAPI")
    );
});

builder.Services.AddScoped<ICategoryRecipeService, CategoryRecipeService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();