# MyRecipe API (Backend)

## Tech Stack


## Project File Structure

## Local Setup

## Testing

## Key Endpoints

| Endpoint                 | Description                                                                                      |
| ------------------------ | -------------------------------------------------------------------------------------------------|
| GET /api/recipes         | Endpoint that gets all seafood recipes from TheMealDb API                                        |
| GET /api/recipes/{id}    | Endpoint that gets a specific seafood recipe from it's ID via TheMealDb API                      |
| POST /api/auth/login     | Endpoint that allows users to authenticate and 'log in' to get access to authenticated endpoints |
| POST /api/auth/signup    | Endpoint that allows users to POST details to sign up to be an authenticated user                |

How to Setup Database with Test Data
-Create Utils.cs (use UtilsExample.cs), change USERNAME to your postgres username.
-In terminal, run "dotnet ef migrations add InitialCreate.
-Then, run "dotnet ef database update (there will be an error regarding connection to port:5432, ignore it!).
-Type "psql", followed by "\l" and look for a database called "MyRecipes".
-Connect to the database using "\c MyRecipes".
-After, type "SELECT \* FROM "Users";" to make sure the test data is there!



