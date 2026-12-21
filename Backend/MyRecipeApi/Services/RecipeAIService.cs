using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public interface IRecipeAIService
{
    Task<RecipeAIResponse> SuggestRecipes(List<string> ingredients);
}

public class RecipeAIService : IRecipeAIService
{
    private readonly HttpClient _httpClient;
    private readonly IRecipeService _recipeService;

    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string _model;

    public RecipeAIService(
        HttpClient httpClient,
        IConfiguration configuration,
        IRecipeService recipeService)
    {
        _httpClient = httpClient;
        _recipeService = recipeService;

        _apiKey = configuration["Nvidia:ApiKey"]
            ?? throw new InvalidOperationException("NVIDIA API key missing.");

        _baseUrl = configuration["Nvidia:BaseUrl"]
            ?? throw new InvalidOperationException("NVIDIA base URL missing.");

        _model = configuration["Nvidia:Model"]
            ?? throw new InvalidOperationException("NVIDIA model missing.");
    }

    public async Task<RecipeAIResponse> SuggestRecipes(List<string> ingredients)
    {
        var cleanIngredients = ingredients
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim().ToLower())
            .Distinct()
            .ToList();

        if (!cleanIngredients.Any())
            return new RecipeAIResponse
            {
                Message = "Please enter a valid ingredient, such as chicken or rice",
                NeedsMoreIngredients = true
            };

        // get max top 10 recipes (by overlapping ingreds) from given ingredients
        var availableRecipes =
            await _recipeService.GetRecipesByIngredients(
                cleanIngredients);

        if (availableRecipes == null || !availableRecipes.Any())
            return new RecipeAIResponse
            {
                Message = "I couldn't find any recipes using those ingredients. Try entering some different ingredients.",
                NeedsMoreIngredients = true
            };

        // get data in a format to give to AI
        var recipeData = availableRecipes.Select(recipe => new
        {
            id = recipe.IdMeal,
            name = recipe.StrMeal,
            cuisine = recipe.StrArea,
            ingredients = GetRecipeIngredients(recipe)
        }).ToList();

        var requestBody = new
        {
            model = _model,

            messages = new[]
            {
                new
                {
                    role = "system",

                    content = """    
                    You are an intelligent recipe recommendation assistant.

                    The user provides a list of ingredients they currently have.
                    You receive a list of recipes retrieved from a recipe database.

                    Your task is to recommend up to 3 recipes that best match
                    the user's available ingredients.

                    Rules:

                    - Only select recipes from the provided list.
                    - Never invent recipe names or IDs.
                    - Prioritise recipes using the most ingredients the user has.
                    - Prefer recipes requiring fewer additional ingredients.

                    IMPORTANT:

                    If the user provides too few ingredients to make meaningful
                    recommendations, do NOT randomly select recipes.

                    For example, if the user only provides "chicken" and there
                    are many possible recipes, ask them to provide more ingredients.

                    Suggest examples of ingredients they could add.

                    If there are enough ingredients to make useful recommendations,
                    return up to 3 recipes.

                    Return valid JSON only.

                    For recommendations:
                    {
                        "recipes": ["52772", "52802", "52959"],
                        "message": "Here are three recipes you could make.",
                        "needsMoreIngredients": false
                    }

                    If more ingredients are needed:
                    {
                        "recipes": [],
                        "message": "Chicken is versatile! Could you provide a few more ingredients, such as rice, pasta or vegetables?",
                        "needsMoreIngredients": true
                    }
                    """
                },

                new
                {
                    role = "user",

                    content = $"""
                        My available ingredients are: 

                        {string.Join(", ", cleanIngredients)}

                        Available recipes:

                        {JsonSerializer.Serialize(recipeData)}
                        """
                }
            },

            temperature = 0.2,
            max_tokens = 1500,
            // any higher reasoning effort uses all tokens for reasoning
            reasoning_effort = "none"
        };

        // send nvidia request
        var url = $"{_baseUrl.TrimEnd('/')}/chat/completions";

        using var request = new HttpRequestMessage(
            HttpMethod.Post, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);

        request.Content = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"NVIDIA API request failed with status code {(int)response.StatusCode}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        
        // read response
        using var document = JsonDocument.Parse(responseJson);

        var root = document.RootElement;

        if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
        {
            throw new InvalidOperationException($"NVIDIA returned no choices.");
        }

        var message = choices[0].GetProperty("message");

        // check whether content exists
        if (!message.TryGetProperty("content", out var content))
        {
            throw new InvalidOperationException($"NVIDIA response has no content field.");
        }

        var aiResponse = content.ValueKind == JsonValueKind.String
            ? content.GetString()
            : null;

        if (string.IsNullOrWhiteSpace(aiResponse))
        {
            throw new InvalidOperationException($"NVIDIA returned empty content.");
        }

        // deserialize selected recipe IDs
        RecipeAIResponse? aiResult;

        try
        {
            aiResult = JsonSerializer.Deserialize<RecipeAIResponse>(
                aiResponse,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
        catch (JsonException)
        {
            throw new InvalidOperationException(
                "The AI returned an invalid recipe response.");
        }

        if (aiResult == null)
        {
            return new RecipeAIResponse
            {
               Message = "Sorry, I couldn't generate recipe suggestions. Please try again." 
            };
        }
            
        if (aiResult.NeedsMoreIngredients)
            return aiResult;
        
        if (aiResult.Recipes == null)
        {
           return new RecipeAIResponse
            {
                Message = "I couldn't find suitable recipe suggestions. Try adding some different ingredients."
            }; 
        }

        // only return results that are actual valid ids
        var selectedIds = aiResult.Recipes
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .ToHashSet();

        aiResult.MatchingRecipes = availableRecipes
            .Where(recipe => selectedIds.Contains(recipe.IdMeal))
            .ToList();

        return aiResult;
    }

    private List<string> GetRecipeIngredients(Recipe recipe)
    {
        return new[]
        {
            recipe.StrIngredient1,
            recipe.StrIngredient2,
            recipe.StrIngredient3,
            recipe.StrIngredient4,
            recipe.StrIngredient5,
            recipe.StrIngredient6,
            recipe.StrIngredient7,
            recipe.StrIngredient8,
            recipe.StrIngredient9,
            recipe.StrIngredient10,
            recipe.StrIngredient11,
            recipe.StrIngredient12,
            recipe.StrIngredient13,
            recipe.StrIngredient14,
            recipe.StrIngredient15,
            recipe.StrIngredient16,
            recipe.StrIngredient17,
            recipe.StrIngredient18,
            recipe.StrIngredient19,
            recipe.StrIngredient20
        }
        .Where(x => !string.IsNullOrWhiteSpace(x))
        .Select(x => x!.Trim())
        .ToList();
    }

}