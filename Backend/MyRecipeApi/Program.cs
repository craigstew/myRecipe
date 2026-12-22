using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
var recipeDatabaseConnectionString = builder.Configuration.GetConnectionString("RecipeDatabase");
if (string.IsNullOrWhiteSpace(recipeDatabaseConnectionString))
{
    throw new InvalidOperationException("Connection string 'RecipeDatabase' is not configured.");
}

builder.Services.AddDbContext<MyRecipeDbContext>(options =>
    options.UseNpgsql(recipeDatabaseConnectionString)
);

var recipeApiUrl = builder.Configuration.GetConnectionString("RECIPEAPI")
    ?? throw new InvalidOperationException("RECIPEAPI connection string is missing.");

var recipeApiUrl = builder.Configuration.GetConnectionString("RECIPEAPI");

if (string.IsNullOrWhiteSpace(recipeApiUrl))
{
    throw new InvalidOperationException("RECIPEAPI connection string is missing.");
}

builder.Services.AddHttpClient("RecipeApi", client =>
{
    client.BaseAddress = new Uri(recipeApiUrl);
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

builder.Services.AddScoped<ICreateRecipeService, CreateRecipeService>();
builder.Services.AddScoped<ICreateRecipeRepository, CreateRecipeRepository>();

builder.Services.AddScoped<IUsersRecipesService, UsersRecipesService>();
builder.Services.AddScoped<IUsersRecipesRepository, UsersRecipesRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();

builder.Services.AddScoped<IFavouriteService, FavouriteService>();
builder.Services.AddScoped<IFavouriteRepository, FavouriteRepository>();

// configure JWT Bearer authentication, allowing the API to validate JWTs sent with incoming requests
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var secret = builder.Configuration["JWT:Secret"]!;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)) 
        };
    });

builder.Services.AddHttpClient<IRecipeAIService, RecipeAIService>();

// register authorisation services to allow endpoint access control using [Authorize]
builder.Services.AddAuthorization();

var app = builder.Build();

// enable authentication and authorisation middleware, allowing [Authorize] to protect specific endpoints
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

