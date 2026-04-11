using System.Net.Http.Headers;
using System.Text.Json;
using Skinet.Api.DTOs;

namespace Skinet.Api.Services;

public class ProductImageSuggestionService
{
    private static readonly string[] AllowedCategories =
    [
        "Uniform Essentials",
        "Everyday Layers",
        "Outerwear",
        "Accessories",
        "Bags & Shoes"
    ];

    private static readonly string[] AllowedBrands =
    [
        "Campus Core",
        "Study Standard",
        "Hallway Co",
        "After Class",
        "School Supply Drive",
        "Community Drop"
    ];

    private static readonly string[] AllowedSections =
    [
        "Women",
        "Men",
        "Jewelry",
        "Other"
    ];

    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<ProductImageSuggestionService> _logger;

    public ProductImageSuggestionService(
        IHttpClientFactory httpFactory,
        IConfiguration config,
        ILogger<ProductImageSuggestionService> logger)
    {
        _httpFactory = httpFactory;
        _config = config;
        _logger = logger;
    }

    public async Task<ProductImageSuggestionDto> SuggestAsync(
        byte[] imageBytes,
        string fileName,
        string? contentType,
        CancellationToken cancellationToken = default)
    {
        var mimeType = string.IsNullOrWhiteSpace(contentType) ? GuessMimeType(fileName) : contentType;

        if (!string.IsNullOrWhiteSpace(_config["OpenAI:ApiKey"]))
        {
            var aiSuggestion = await TryOpenAiSuggestionAsync(imageBytes, fileName, mimeType!, cancellationToken);
            if (aiSuggestion is not null)
                return aiSuggestion;
        }

        return BuildFallbackSuggestion(fileName);
    }

    private async Task<ProductImageSuggestionDto?> TryOpenAiSuggestionAsync(
        byte[] imageBytes,
        string fileName,
        string mimeType,
        CancellationToken cancellationToken)
    {
        try
        {
            var apiKey = _config["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
                return null;

            var model = _config["OpenAI:VisionModel"] ?? "gpt-5.4-mini";
            var prompt = BuildPrompt(fileName);

            var client = _httpFactory.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = JsonContent.Create(new
            {
                model,
                temperature = 0.2,
                max_output_tokens = 300,
                input = new[]
                {
                    new
                    {
                        role = "user",
                        content = new object[]
                        {
                            new
                            {
                                type = "input_text",
                                text = prompt
                            },
                            new
                            {
                                type = "input_image",
                                image_url = $"data:{mimeType};base64,{Convert.ToBase64String(imageBytes)}"
                            }
                        }
                    }
                },
                text = new
                {
                    format = new
                    {
                        type = "json_schema",
                        name = "product_image_suggestion",
                        strict = true,
                        schema = new
                        {
                            type = "object",
                            additionalProperties = false,
                            required = new[]
                            {
                                "name",
                                "description",
                                "category",
                                "brand",
                                "section",
                                "confidence",
                                "reasoning"
                            },
                            properties = new
                            {
                                name = new { type = "string" },
                                description = new { type = "string" },
                                category = new { type = "string", @enum = AllowedCategories },
                                brand = new { type = "string", @enum = AllowedBrands },
                                section = new { type = "string", @enum = AllowedSections },
                                confidence = new { type = "number" },
                                reasoning = new { type = "string" }
                            }
                        }
                    }
                }
            });

            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning("OpenAI image categorization failed: {Error}", errorText);
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            using var document = JsonDocument.Parse(responseJson);
            var content = ExtractOpenAiText(document.RootElement);
            if (string.IsNullOrWhiteSpace(content))
                return null;

            var suggestion = JsonSerializer.Deserialize<ProductImageSuggestionDto>(
                content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return suggestion is null ? null : NormalizeSuggestion(suggestion);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "OpenAI image categorization fell back to local heuristics.");
            return null;
        }
    }

    private static string BuildPrompt(string fileName) => $$"""
        You are helping an admin sort a donated item into a school/community closet catalog based only on its photo.

        Look at the uploaded image and return ONLY JSON in this exact structure:
        {
          "name": "short item name, 2-5 words",
          "description": "one warm sentence for a donation catalog",
          "category": "one of: Uniform Essentials, Everyday Layers, Outerwear, Accessories, Bags & Shoes",
          "brand": "one of: Campus Core, Study Standard, Hallway Co, After Class, School Supply Drive, Community Drop",
          "section": "one of: Women, Men, Jewelry, Other",
          "confidence": 0.0,
          "reasoning": "short explanation of what you saw"
        }

        Sorting rules:
        - Bags, backpacks, totes, sneakers, boots, loafers, and similar items => Bags & Shoes and section Other
        - Scarves, ties, beanies, socks, glasses, jewelry, and small accessory items => Accessories and section Jewelry
        - Jackets, hoodies, coats, rainwear, puffer layers, and similar outer layers => Outerwear
        - School basics like polos, button-ups, skirts, dresses, shorts, and uniform pants => Uniform Essentials
        - Casual tops, cardigans, joggers, tees, and soft layers => Everyday Layers
        - T-shirts, polos, button-up shirts, henleys, and similar tops shown on a male-presenting model should go to section Men, not Other
        - Dresses, skirts, blouses, and women-focused uniform pieces shown on a female-presenting model should go to section Women
        - Pick the closest option when the image is ambiguous and lower the confidence
        - Keep the description grounded in a school or community donation setting
        - Use section Other only for bags, shoes, mixed utility items, or clothing that is truly unclear or unisex from the photo
        - If the item is a shirt or top and the model cues look masculine, prefer Men over Other
        - If the item is a shirt or top and the model cues look feminine, prefer Women over Other
        - Name the item concretely, such as "Black Crewneck Tee", "Men's Polo Shirt", "Canvas Backpack", or "Striped Scarf"

        File name for extra hint only: {{fileName}}
        """;

    private static string? ExtractOpenAiText(JsonElement root)
    {
        if (root.TryGetProperty("output_text", out var outputText))
        {
            if (outputText.ValueKind == JsonValueKind.String)
                return outputText.GetString();

            if (outputText.ValueKind == JsonValueKind.Array)
            {
                var chunks = outputText
                    .EnumerateArray()
                    .Where(part => part.ValueKind == JsonValueKind.String)
                    .Select(part => part.GetString())
                    .Where(part => !string.IsNullOrWhiteSpace(part));

                var joined = string.Join("", chunks);
                if (!string.IsNullOrWhiteSpace(joined))
                    return joined;
            }
        }

        if (!root.TryGetProperty("output", out var output) || output.ValueKind != JsonValueKind.Array)
            return null;

        foreach (var item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("content", out var contentArray) || contentArray.ValueKind != JsonValueKind.Array)
                continue;

            foreach (var content in contentArray.EnumerateArray())
            {
                if (content.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
                    return text.GetString();
            }
        }

        return null;
    }

    private static ProductImageSuggestionDto NormalizeSuggestion(ProductImageSuggestionDto suggestion)
    {
        var category = AllowedCategories.Contains(suggestion.Category)
            ? suggestion.Category
            : "Everyday Layers";

        var brand = AllowedBrands.Contains(suggestion.Brand)
            ? suggestion.Brand
            : "Community Drop";

        var rawSection = AllowedSections.Contains(suggestion.Section)
            ? suggestion.Section
            : InferSectionFromCategory(category);

        var confidence = Math.Clamp(suggestion.Confidence, 0.05, 0.99);
        var name = string.IsNullOrWhiteSpace(suggestion.Name)
            ? BuildGenericName(category)
            : suggestion.Name.Trim();

        var description = string.IsNullOrWhiteSpace(suggestion.Description)
            ? BuildDescription(name, category)
            : suggestion.Description.Trim();

        var reasoning = string.IsNullOrWhiteSpace(suggestion.Reasoning)
            ? "Suggested from the uploaded photo."
            : suggestion.Reasoning.Trim();

        var section = RefineSection(rawSection, category, name, description, reasoning);

        return new ProductImageSuggestionDto(name, description, category, brand, section, confidence, reasoning);
    }

    private static ProductImageSuggestionDto BuildFallbackSuggestion(string fileName)
    {
        var cleaned = Path.GetFileNameWithoutExtension(fileName)
            .Replace('-', ' ')
            .Replace('_', ' ')
            .Trim();

        var lower = cleaned.ToLowerInvariant();
        var (category, section, brand, name) = lower switch
        {
            var text when ContainsAny(text, "backpack", "bag", "tote", "shoe", "sneaker", "boot", "loafer", "heel", "slipper")
                => ("Bags & Shoes", "Other", "School Supply Drive", TitleCaseOrDefault(cleaned, "Carry Item")),
            var text when ContainsAny(text, "scarf", "beanie", "sock", "tie", "glasses", "sunglasses", "jewel", "bracelet", "ring", "necklace", "watch")
                => ("Accessories", "Jewelry", "Campus Core", TitleCaseOrDefault(cleaned, "Accessory Item")),
            var text when ContainsAny(text, "jacket", "coat", "hoodie", "vest", "rain")
                => ("Outerwear", "Other", "After Class", TitleCaseOrDefault(cleaned, "Outerwear Piece")),
            var text when ContainsAny(text, "dress", "skirt", "blouse", "cardigan")
                => ("Uniform Essentials", "Women", "Hallway Co", TitleCaseOrDefault(cleaned, "Uniform Piece")),
            var text when ContainsAny(text, "polo", "shirt", "tee", "short", "pants", "trouser", "jogger", "uniform")
                => ("Uniform Essentials", "Men", "Study Standard", TitleCaseOrDefault(cleaned, "School Basic")),
            _ => ("Everyday Layers", "Other", "Community Drop", TitleCaseOrDefault(cleaned, "Community Donation Item"))
        };

        return new ProductImageSuggestionDto(
            name,
            BuildDescription(name, category),
            category,
            brand,
            section,
            0.34,
            "Suggested from local file-name heuristics because AI image categorization is not configured."
        );
    }

    private static bool ContainsAny(string source, params string[] needles) =>
        needles.Any(source.Contains);

    private static string TitleCaseOrDefault(string value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value) || Guid.TryParse(value, out _))
            return fallback;

        var words = value
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(5)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..].ToLowerInvariant());

        var result = string.Join(' ', words);
        return string.IsNullOrWhiteSpace(result) ? fallback : result;
    }

    private static string BuildDescription(string name, string category) => category switch
    {
        "Accessories" => $"A useful donated accessory item ready for sorting into the community closet: {name}.",
        "Bags & Shoes" => $"A practical donated carry or footwear item that can support students quickly: {name}.",
        "Outerwear" => $"A donated outer layer that can help with school days, weather changes, and community needs: {name}.",
        "Uniform Essentials" => $"A school-ready donated basic that fits daily wear and closet support needs: {name}.",
        _ => $"A flexible donated clothing item prepared for the community closet catalog: {name}."
    };

    private static string BuildGenericName(string category) => category switch
    {
        "Accessories" => "Accessory Item",
        "Bags & Shoes" => "Carry Item",
        "Outerwear" => "Outerwear Piece",
        "Uniform Essentials" => "School Basic",
        _ => "Donation Item"
    };

    private static string InferSectionFromCategory(string category) => category switch
    {
        "Accessories" => "Jewelry",
        "Bags & Shoes" => "Other",
        _ => "Other"
    };

    private static string RefineSection(string currentSection, string category, string name, string description, string reasoning)
    {
        if (category == "Accessories")
            return "Jewelry";

        if (category == "Bags & Shoes")
            return "Other";

        var combined = $"{name} {description} {reasoning}".ToLowerInvariant();

        var mensClothingCue =
            ContainsAny(combined, " men's ", " mens ", "male", "man ", "masculine", "boy ") ||
            (ContainsAny(combined, "shirt", "tee", "t-shirt", "polo", "button-up", "henley", "crewneck") &&
             ContainsAny(combined, "model", "wearing", "top"));

        var womensClothingCue =
            ContainsAny(combined, " women's ", " womens ", "female", "woman ", "feminine", "girl ") ||
            ContainsAny(combined, "dress", "skirt", "blouse");

        if (currentSection == "Other")
        {
            if (mensClothingCue)
                return "Men";

            if (womensClothingCue)
                return "Women";
        }

        return currentSection;
    }

    private static string? GuessMimeType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };
    }
}
