# Backend

How to Setup Database with Test Data
-Create Utils.cs (use UtilsExample.cs), change USERNAME to your postgres username.
-In terminal, run "dotnet ef migrations add InitialCreate.
-Then, run "dotnet ef database update (there will be an error regarding connection to port:5432, ignore it!).
-Type "psql", followed by "\l" and look for a database called "MyRecipes".
-Connect to the database using "\c MyRecipes".
-After, type "SELECT \* FROM "Users";" to make sure the test data is there!
