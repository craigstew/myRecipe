using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MyRecipeApi.Migrations
{
    /// <inheritdoc />
    public partial class initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserFavourites",
                columns: table => new
                {
                    FavouriteId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    IdMeal = table.Column<string>(type: "text", nullable: false),
                    CreationTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFavourites", x => x.FavouriteId);
                });

            migrationBuilder.CreateTable(
                name: "UserRecipes",
                columns: table => new
                {
                    IdMeal = table.Column<string>(type: "text", nullable: false),
                    StrMeal = table.Column<string>(type: "text", nullable: false),
                    StrMealAlternate = table.Column<string>(type: "text", nullable: true),
                    StrCategory = table.Column<string>(type: "text", nullable: false),
                    StrArea = table.Column<string>(type: "text", nullable: true),
                    StrCountry = table.Column<string>(type: "text", nullable: false),
                    StrInstructions = table.Column<string>(type: "text", nullable: false),
                    StrMealThumb = table.Column<string>(type: "text", nullable: false),
                    StrTags = table.Column<string>(type: "text", nullable: true),
                    StrYoutube = table.Column<string>(type: "text", nullable: true),
                    StrIngredient1 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient2 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient3 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient4 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient5 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient6 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient7 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient8 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient9 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient10 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient11 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient12 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient13 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient14 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient15 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient16 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient17 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient18 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient19 = table.Column<string>(type: "text", nullable: true),
                    StrIngredient20 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure1 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure2 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure3 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure4 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure5 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure6 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure7 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure8 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure9 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure10 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure11 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure12 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure13 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure14 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure15 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure16 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure17 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure18 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure19 = table.Column<string>(type: "text", nullable: true),
                    StrMeasure20 = table.Column<string>(type: "text", nullable: true),
                    StrSource = table.Column<string>(type: "text", nullable: true),
                    StrImageSource = table.Column<string>(type: "text", nullable: true),
                    StrCreativeCommonsConfirmed = table.Column<string>(type: "text", nullable: true),
                    DateModified = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRecipes", x => x.IdMeal);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    CreationTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.InsertData(
                table: "UserFavourites",
                columns: new[] { "FavouriteId", "CreationTimeStamp", "IdMeal", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "52772", 2 },
                    { 2, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "52774", 2 },
                    { 3, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "52774", 4 }
                });

            migrationBuilder.InsertData(
                table: "UserRecipes",
                columns: new[] { "IdMeal", "DateModified", "StrArea", "StrCategory", "StrCountry", "StrCreativeCommonsConfirmed", "StrImageSource", "StrIngredient1", "StrIngredient10", "StrIngredient11", "StrIngredient12", "StrIngredient13", "StrIngredient14", "StrIngredient15", "StrIngredient16", "StrIngredient17", "StrIngredient18", "StrIngredient19", "StrIngredient2", "StrIngredient20", "StrIngredient3", "StrIngredient4", "StrIngredient5", "StrIngredient6", "StrIngredient7", "StrIngredient8", "StrIngredient9", "StrInstructions", "StrMeal", "StrMealAlternate", "StrMealThumb", "StrMeasure1", "StrMeasure10", "StrMeasure11", "StrMeasure12", "StrMeasure13", "StrMeasure14", "StrMeasure15", "StrMeasure16", "StrMeasure17", "StrMeasure18", "StrMeasure19", "StrMeasure2", "StrMeasure20", "StrMeasure3", "StrMeasure4", "StrMeasure5", "StrMeasure6", "StrMeasure7", "StrMeasure8", "StrMeasure9", "StrSource", "StrTags", "StrYoutube" },
                values: new object[,]
                {
                    { "52772", null, "Japanese", "Chicken", "Japan", null, null, "soy sauce", "", "", "", "", "", "", null, null, null, null, "water", null, "brown sugar", "ground ginger", "minced garlic", "cornstarch", "chicken breasts", "stir-fry vegetables", "brown rice", "Preheat oven to 350° F. Spray a 9x13-inch baking pan with non-stick spray.\r\nCombine soy sauce, ½ cup water, brown sugar, ginger and garlic in a small saucepan and cover. Bring to a boil over medium heat. Remove lid and cook for one minute once boiling.\r\nMeanwhile, stir together the corn starch and 2 tablespoons of water in a separate dish until smooth. Once sauce is boiling, add mixture to the saucepan and stir to combine. Cook until the sauce starts to thicken then remove from heat.\r\nPlace the chicken breasts in the prepared pan. Pour one cup of the sauce over top of chicken. Place chicken in oven and bake 35 minutes or until cooked through. Remove from oven and shred chicken in the dish using two forks.\r\n*Meanwhile, steam or cook the vegetables according to package directions.\r\nAdd the cooked vegetables and rice to the casserole dish with the chicken. Add most of the remaining sauce, reserving a bit to drizzle over the top when serving. Gently toss everything together in the casserole dish until combined. Return to oven and cook 15 minutes. Remove from oven and let stand 5 minutes before serving. Drizzle each serving with remaining sauce. Enjoy!", "Teriyaki Chicken Casserole", null, "https://www.themealdb.com/images/media/meals/wvpsxx1468256321.jpg", "3/4 cup", "", "", "", "", "", "", null, null, null, null, "1/2 cup", null, "1/4 cup", "1/2 teaspoon", "1/2 teaspoon", "4 Tablespoons", "2", "1 (12 oz.)", "3 cups", null, "Meat,Casserole", "https://www.youtube.com/watch?v=4aZr5hZXP_s" },
                    { "52774", null, "Thai", "Chicken", "Thailand", null, null, "rice stick noodles", "Chicken", "Egg", "Chinese broccoli", "", "", "", null, null, null, null, "dark soy sauce", null, "oyster sauce", "soy sauce", "white vinegar", "sugar", "water", "peanut oil", "garlic", "Mix Sauce in small bowl.\r\nMince garlic into wok with oil. Place over high heat, when hot, add chicken and Chinese broccoli stems, cook until chicken is light golden.\r\nPush to the side of the wok, crack egg in and scramble. Don't worry if it sticks to the bottom of the wok - it will char and which adds authentic flavour.\r\nAdd noodles, Chinese broccoli leaves and sauce. Gently mix together until the noodles are stained dark and leaves are wilted. Serve immediately!", "Pad See Ew", null, "https://www.themealdb.com/images/media/meals/uuuspp1468263334.jpg", "6oz/180g", "1 cup", "1", "4 cups", "", "", "", null, null, null, null, "2 tbsp", null, "2 tbsp", "2 tsp", "2 tsp", "2 tsp", "2 tbsp", "2 tbsp", "2 cloves", null, "Pasta", "https://www.youtube.com/watch?v=Ohy1DELF4is" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserID", "CreationTimeStamp", "Email", "Name", "Password" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "craig@kpmg.com", "Craig", "AQAAAAIAAYagAAAAEDYwWR1J7PlfRlJZPdfx7u8I8qu384wh5qAmzmN3vsjaVAVj+Xm9f8v+pvkcsWK6Fw==" },
                    { 2, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "amelia@kpmg.com", "Amelia", "AQAAAAIAAYagAAAAEGGpqavzu+qpQ2LqrSGYhACyh4GaSSAPmeokgtWAUlnN5egsS4MvzWvTALY6hhaMZA==" },
                    { 3, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "mo@kpmg.com", "Mo", "AQAAAAIAAYagAAAAEGpsrVDY7HS0UMLEq+U8PU3C7h+V5+zBRmxVbjYnk51PkvG0HcJ8QkWnQ1yd7TD53g==" },
                    { 4, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "nikki@kpmg.com", "Nikki", "AQAAAAIAAYagAAAAEOkAvx5DX9mrlwLZKHpRQnM6hdoxuCEu8I08QPAEe2drLO/+oLdIG7SaCOpxhoX76g==" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserFavourites");

            migrationBuilder.DropTable(
                name: "UserRecipes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
