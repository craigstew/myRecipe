# Backend

How to Setup Database with Test Data
-Create Utils.cs (use UtilsExample.cs), change USERNAME to your postgres username.
-In terminal, run "dotnet ef migrations add InitialCreate.
-Then, run "dotnet ef database update (there will be an error regarding connection to port:5432, ignore it!).
-Type "psql", followed by "\l" and look for a database called "MyRecipes".
-Connect to the database using "\c MyRecipes".
-After, type "SELECT \* FROM "Users";" to make sure the test data is there!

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
