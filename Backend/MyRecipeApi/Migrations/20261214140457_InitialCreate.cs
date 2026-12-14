using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyRecipeApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    IdMeal = table.Column<string>(type: "text", nullable: false),
                    StrMeal = table.Column<string>(type: "text", nullable: false),
                    StrMealAlterate = table.Column<string>(type: "text", nullable: true),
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
                    DateModified = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.IdMeal);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    UserEmail = table.Column<string>(type: "text", nullable: false),
                    UserPassword = table.Column<string>(type: "text", nullable: false),
                    CreationTimeStamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
