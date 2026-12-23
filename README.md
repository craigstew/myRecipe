# myRecipe

A full-stack recipe discovery and cookbook app built with Next.js and ASP.NET Core.

Browse recipes, search and filter them, save favourites, and create or manage your own recipes with a secure account.

By Craig, Mo, Nikki, Amelia, Osman, Jefferson & Devmin

# Tech Stack
Frontend: Next.js, React, TypeScript, Tailwind CSS, Vitest

Backend: ASP.NET Core, Entity Framework Core, PostgreSQL, JWT authentication

External API: TheMealDB

# Getting Started

Prerequisites:
    Node.js 22.12 or newer
    .NET 10 SDK
    PostgreSQL
    dotnet-ef


## Run locally


### Backend

1. Create `Utils.cs`: Copy `Utils.Example.cs` to `Utils.cs` and replace `YOUR_USERNAME` in the connection string (`Host=localhost;Port=5432;Database=MyRecipes;Username=YOUR_USERNAME;Password=`) with your local PostgreSQL username.

2. Set `JWT:Secret` in `appsettings.json`. Generate a local key with:

    ```bash
    openssl rand -base64 32
    ```

3. Configure application settings: Add your external API URL and generated JWT key to an `appsettings.Development.json` file following the structure listed in `appsettings.Example.Development.json`.

### Database Setup

1. Create and apply migrations from the MyRecipeApi directory to create MyRecipes and seed initial records:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

_Note: Initial warnings on port 5432 can be ignored during the `database update` command_


2. Start the API:

```bash
dotnet run --project MyRecipeApi
```

3. Access Swagger UI for interactive API docs: `http://localhost:<YOUR_PORT>/swagger`


### Start the frontend

Before starting or building the frontend, create Frontend/myrecipe-frontend/.env.local with API_BASE_URL=http://localhost:5043. Use your ASP.NET API URL if it differs.


In a separate terminal, run:

```bash
cd Frontend/myrecipe-frontend
npm install
npm run dev
```

Open `http://localhost:3000`.
