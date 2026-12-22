using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyRecipeApi.Migrations
{
    public partial class AddStructuredRecipeIngredients : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    IdMeal = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserID = table.Column<int>(type: "integer", nullable: false),
                    MealName = table.Column<string>(type: "text", nullable: false),
                    MealCategory = table.Column<string>(type: "text", nullable: false),
                    MealCountry = table.Column<string>(type: "text", nullable: false),
                    StrInstructions = table.Column<string>(type: "text", nullable: false),
                    StrMealThumb = table.Column<string>(type: "text", nullable: false),
                    Ingredients = table.Column<List<string>>(type: "text[]", nullable: false),
                    IngredientMeasurements = table.Column<List<string>>(type: "text[]", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.IdMeal);
                    table.ForeignKey(
                        name: "FK_Recipes_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeIngredients",
                columns: table => new
                {
                    UserRecipeId = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredients", x => new { x.UserRecipeId, x.SortOrder });
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Recipes_UserRecipeId",
                        column: x => x.UserRecipeId,
                        principalTable: "Recipes",
                        principalColumn: "IdMeal",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[]
                {
                    "IdMeal", "IngredientMeasurements", "Ingredients", "MealCategory", "MealCountry",
                    "MealName", "StrInstructions", "StrMealThumb", "UserID"
                },
                values: new object[,]
                {
                    {
                        1, new List<string>(), new List<string>(), "Chicken", "Italian",
                        "Creamy Garlic Chicken Pasta",
                        "Bring a large pot of salted water to the boil. Cook the pasta according to the packet instructions. Meanwhile, heat olive oil in a frying pan over medium heat. Add the diced chicken and cook until golden and fully cooked. Add the minced garlic and cook for another minute. Pour in the double cream and stir in the grated Parmesan cheese. Season with salt and black pepper. Allow the sauce to simmer until it thickens. Add the cooked pasta and stir until fully coated in the sauce. Serve with extra Parmesan cheese.",
                        "https://static.thenounproject.com/png/food-icon-7535516-512.png", 1
                    },
                    {
                        2, new List<string>(), new List<string>(), "Seafood", "American",
                        "Honey Garlic Salmon",
                        "Preheat the oven to 200°C. In a small bowl, combine the honey, soy sauce, minced garlic and lemon juice. Place the salmon fillets on a baking tray lined with baking paper. Pour the honey garlic mixture over the salmon, making sure each fillet is coated. Season with salt and black pepper. Bake for 12-15 minutes or until the salmon is cooked through. Meanwhile, steam the broccoli until tender. Serve the salmon with the broccoli and drizzle any remaining sauce over the top.",
                        "https://static.thenounproject.com/png/food-icon-7535516-512.png", 2
                    }
                });

            migrationBuilder.InsertData(
                table: "RecipeIngredients",
                columns: new[] { "SortOrder", "UserRecipeId", "Amount", "Name", "Unit" },
                values: new object[,]
                {
                    { 0, 1, 2m, "chicken breast", "piece" },
                    { 1, 1, 300m, "penne pasta", "g" },
                    { 2, 1, 200m, "double cream", "ml" },
                    { 3, 1, 3m, "garlic", "clove" },
                    { 4, 1, 50m, "Parmesan cheese", "g" },
                    { 5, 1, 2m, "olive oil", "tbsp" },
                    { 6, 1, 1m, "salt", "tsp" },
                    { 7, 1, 1m, "black pepper", "tsp" },
                    { 0, 2, 2m, "salmon fillets", "piece" },
                    { 1, 2, 3m, "honey", "tbsp" },
                    { 2, 2, 2m, "soy sauce", "tbsp" },
                    { 3, 2, 2m, "garlic", "clove" },
                    { 4, 2, 1m, "lemon juice", "tbsp" },
                    { 5, 2, 200m, "broccoli", "g" },
                    { 6, 2, 1m, "salt", "tsp" },
                    { 7, 2, 1m, "black pepper", "tsp" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_UserID",
                table: "Recipes",
                column: "UserID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "RecipeIngredients");
            migrationBuilder.DropTable(name: "Recipes");
        }
    }
}
