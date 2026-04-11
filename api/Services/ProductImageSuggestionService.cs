using System.Net.Http.Headers;
using System.Text.Json;
using Skinet.Api.Data;
using Skinet.Api.DTOs;

namespace Skinet.Api.Services;

public class ProductImageSuggestionService
{
    private static readonly string[] AllowedCategories = ProductCategories.All;

    private static readonly string[] AllowedBrands =
    [
        "Campus Core",
        "Study Standard",
        "Hallway Co",
        "After Class",
        "Step Up",
        "Home Basics",
        "Bright Start",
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
          "category": "one of: Clothes, Bags, School, Kitchen Stuff, Appliances, Jewlery, Other",
          "brand": "one of: Campus Core, Study Standard, Hallway Co, After Class, Step Up, Home Basics, Bright Start, School Supply Drive, Community Drop",
          "section": "one of: Women, Men, Jewelry, Other",
          "confidence": 0.0,
          "reasoning": "short explanation of what you saw"
        }

        Sorting rules:
        - Shirts, pants, dresses, skirts, hoodies, jackets, coats, shoes, socks, and other wearable items => Clothes
        - Backpacks, lunch totes, reusable totes, drawstring bags, and other carry bags => Bags
        - Notebooks, folders, binders, pencils, calculators, and classroom supplies => School
        - Scarves, ties, beanies, glasses, jewelry, watches, and small personal accessories => Jewlery and section Jewelry
        - Pots, pans, bowls, cups, plates, utensils, blenders, toasters, and cookware => Kitchen Stuff
        - Lamps, fans, printers, chargers, phones, tablets, laptops, power strips, alarm clocks, and small appliances or electronics => Appliances
        - Use Other for mixed utility items or anything that does not fit the other categories
        - T-shirts, polos, button-up shirts, henleys, and similar tops shown on a male-presenting model should go to section Men, not Other
        - Dresses, skirts, blouses, and women-focused uniform pieces shown on a female-presenting model should go to section Women
        - Pick the closest option when the image is ambiguous and lower the confidence
        - Keep the description grounded in a school or community donation setting
        - Use section Other only for non-clothing items, mixed utility items, or clothing that is truly unclear or unisex from the photo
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
        var category = ProductCategories.Normalize(suggestion.Category);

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
            var text when ContainsAny(text, "backpack", "bag", "tote", "drawstring", "duffel", "lunch bag")
                => (ProductCategories.Bags, "Other", "School Supply Drive", TitleCaseOrDefault(cleaned, "Bag")),
            var text when ContainsAny(text, "book", "textbook", "novel", "notebook", "magazine", "comic", "pen", "pencil", "ruler", "scissors", "glue", "stapler", "backpack", "folder", "binder", "calculator")
                => (ProductCategories.School, "Other", "School Supply Drive", TitleCaseOrDefault(cleaned, "School Item")),
            var text when ContainsAny(text, "pot", "pan", "plate", "cup", "mug", "bowl", "fork", "spoon", "knife", "kitchen", "blender", "toaster", "microwave", "dish")
                => (ProductCategories.KitchenStuff, "Other", "Community Drop", TitleCaseOrDefault(cleaned, "Kitchen Item")),
            var text when ContainsAny(text, "lamp", "fan", "printer", "monitor", "screen", "tablet", "laptop", "phone", "charger", "speaker", "headphone", "appliance", "power strip", "clock")
                => (ProductCategories.Appliances, "Other", "Bright Start", TitleCaseOrDefault(cleaned, "Appliance")),
            var text when ContainsAny(text, "scarf", "beanie", "tie", "glasses", "jewel", "bracelet", "ring", "necklace", "watch", "earring")
                => (ProductCategories.Jewlery, "Other", "Campus Core", TitleCaseOrDefault(cleaned, "Accessory Item")),
            var text when ContainsAny(text, "jacket", "coat", "hoodie", "vest", "shirt", "tee", "dress", "skirt", "pants", "shorts", "shoe", "sneaker", "boot", "sock", "cardigan", "sweater", "polo")
                => (ProductCategories.Clothes, "Other", "After Class", TitleCaseOrDefault(cleaned, "Clothing Item")),
            _ => (ProductCategories.Other, "Other", "Community Drop", TitleCaseOrDefault(cleaned, "Donation Item"))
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
        ProductCategories.Clothes       => $"A donated clothing item ready for the community closet: {name}.",
        ProductCategories.Bags          => $"A donated bag ready to help a student carry daily essentials: {name}.",
        ProductCategories.Jewlery       => $"A donated accessory or jewelry item for the community closet: {name}.",
        ProductCategories.KitchenStuff  => $"A donated kitchen item that can support community needs: {name}.",
        ProductCategories.Appliances    => $"A donated appliance or device that can support daily student needs: {name}.",
        ProductCategories.School        => $"A donated school item ready for students: {name}.",
        _                               => $"A donated item prepared for the community closet catalog: {name}."
    };

    private static string BuildGenericName(string category) => category switch
    {
        ProductCategories.Clothes      => "Clothing Item",
        ProductCategories.Bags         => "Bag",
        ProductCategories.Jewlery      => "Accessory Item",
        ProductCategories.KitchenStuff => "Kitchen Item",
        ProductCategories.Appliances   => "Appliance",
        ProductCategories.School       => "School Item",
        _                              => "Donation Item"
    };

    private static string InferSectionFromCategory(string category) => "Other";

    private static string RefineSection(string currentSection, string category, string name, string description, string reasoning)
    {
        if (category == ProductCategories.Jewlery)
            return "Jewelry";

        if (category != ProductCategories.Clothes)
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
