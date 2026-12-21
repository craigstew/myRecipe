# MyRecipe API (Backend)

An ASP.NET Core Web API that combines a PostgreSQL with TheMealDb API for browsing recipes. This app also allows for managing user accounts, saving user favourites, and creating new recipes behind JWT Bearer authentication.

## Tech Stack

* Framework: ASP.NET Core (.NET)
* Database & ORM: PostgreSQL
* Authentication & Security: HMAC-SHA256 JWT Bearer tokens (1-hour expiry) & ASP.NET Core Identity IPasswordHasher<User>
* API Documentation: Swagger
* External Integration: Named HttpClient (RecipeApi) querying TheMealDB (filter.php?c=Seafood and lookup.php?i={id})

## Project File Structure

FIX

leaving this till everything is in so dw about this

## Prerequisets

* .NET SDK (with dotnet-ef CLI tools installed)
* PostgreSQL running locally on port 5432

## Setup

### Configuration

1. Create `Utils.cs`: Copy `Utils.Example.cs` to `Utils.cs` and replace `YOUR_USERNAME` in the connection string (`Host=localhost;Port=5432;Database=MyRecipes;Username=YOUR_USERNAME;Password=`) with your local PostgreSQL username.

2. Set `JWT:Secret` in `appsettings.json`. Generate a local key with:

    ```bash
    openssl rand -base64 32
    ```

3. Configure application settings: Add your external API URL and generated JWT key to an `appsettings.Development.json` file following the structure listed in `appsettings.Example.Development.json`.

### Database Setup

1. Create and apply migrations from the MyRecipeApi directory to create MyRecipes and seed initial records:

```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

_Note: Initial warnings on port 5432 can be ignored during the `database update` command_

2. Verify seeded data to ensure database contains expected data by connecting to the database and querying the created tables.

Access database:
```
psql MyRecipes
```

Run Query (`"TableName"` should be replaced with either `"Users"`, `"UserFavourites"` or `"Recipes"`):
```
SELECT * FROM "TableName"
```

3. Start the API:

```
dotnet run --project MyRecipeApi
```

4. Access Swagger UI for interactive API docs: `http://localhost:<YOUR_PORT>/swagger`


## Endpoints

| Endpoint                                        | Description                                                               |
| ------------------------------------------------|---------------------------------------------------------------------------|
| GET /api/recipes                                | Gets all seafood recipes from TheMealDb API                               |
| ------------------------------------------------|---------------------------------------------------------------------------|
| GET /api/recipes/{id}                           | Gets a specific seafood recipe from it's ID via TheMealDb API             |
| ------------------------------------------------|---------------------------------------------------------------------------|
| POST /api/auth/login                            | Allows users to authenticate and 'log in' to get access to                |
|                                                 | authenticated endpoints                                                   |
| ------------------------------------------------|---------------------------------------------------------------------------|
| POST /api/auth/signup                           | Allows users to POST details to sign up to be an authenticated user       |
| ------------------------------------------------|---------------------------------------------------------------------------|
| POST /api/recipes/{recipeId}/favourite          | Allows users to save a recipe to a favourites list                        |
| ------------------------------------------------|---------------------------------------------------------------------------|
| DELETE /api/recipes/{recipeId}/favourite/delete | Removes a recipe from a user's favourites list                            |
| ------------------------------------------------|---------------------------------------------------------------------------|



## Testing


## Run the tests
From the repo root:

```bash
dotnet test Backend/myRecipe.Tests
```

To run only the database tests:

```bash
dotnet test Backend/myRecipe.Tests --filter MyRecipeDbContextTests
```

### How the test database works
- The tests use a separate database called `MyRecipes_Tests`, so your `MyRecipes` data is never touched.
- Before each test, the database is deleted and created again from the models, with the
  seed data from `MyRecipeApi/Data/Users.json` and `Recipes.json`.
- You don't need to create `MyRecipes_Tests` yourself.

### What the tests check
- The context points at `MyRecipes_Tests`, not the main database.
- The test database can be connected to.
- Users and recipes are seeded.
- The test database can be dropped.
- The test database can store a hardcoded user. 

### Code coverage
To generate a code coverage report, run the following commands from the backend directory:
1. install ReportGenerator (first time only)
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
```
2. run tests and collect coverage
```bash
dotnet test myRecipe.Tests/myRecipe.Tests.csproj --collect:"XPlat Code Coverage"
```
3. generate html report (excluding migrations)
```bash
reportgenerator -reports:"myRecipe.Tests/**/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html -classfilters:"-MyRecipeApi.Migrations.*"
4. view report (mac)
```bash
open coveragereport/index.html
```
