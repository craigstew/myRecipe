using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

//builder.Services.AddDbContext<myRecipeDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("RecipeDatabase")));

builder.Services.AddHttpClient("RecipeApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration.GetConnectionString("RECIPEAPI")
    );
});

builder.Services.AddScoped<ICategoryRecipeRepository>(serviceProvider =>
    new CategoryRecipeRepository(
        serviceProvider.GetRequiredService<IHttpClientFactory>().CreateClient("RecipeApi")
    )
);

builder.Services.AddScoped<IRecipeRepository>(serviceProvider =>
    new RecipeRepository(
        serviceProvider.GetRequiredService<IHttpClientFactory>().CreateClient("RecipeApi")
    )
);

builder.Services.AddScoped<ICategoryRecipeService, CategoryRecipeService>();
builder.Services.AddScoped<IRecipeService, RecipeService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IPasswordHelper, PasswordHelper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

