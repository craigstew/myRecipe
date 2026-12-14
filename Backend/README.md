# Backend

To set up database locally:
-Copy `appsettings.Example.Development.json` to `appsettings.Development.json` and fill in your Postgres password
-Create a `myrecipe` database and a `recipe` user in Postgres
-Run `dotnet ef database update` from `Backend/MyRecipeApi`