using System.Text.Json;

internal class UtilsExample
{
	public const string CONNECTION_STRING = "Host=localhost;Port=5432;Database=MyRecipes;Username=YOUR_USERNAME;Password=";
	public static T DeserializeFromFile<T>(string filePath)
	{
		var json = File.ReadAllText(filePath);

		return JsonSerializer.Deserialize<T>(json)
			?? throw new InvalidOperationException(
				$"Could not deserialize JSON from file: {filePath}"
			);
	}
}
