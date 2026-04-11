using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text.Json;
using Skinet.Api.Data;
using Skinet.Api.DTOs;

namespace Skinet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<ChatController> _logger;

    public ChatController(
        AppDbContext context,
        IHttpClientFactory httpFactory,
        IConfiguration config,
        ILogger<ChatController> logger)
    {
        _context = context;
        _httpFactory = httpFactory;
        _config = config;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message is required.");

        var apiKey = _config["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
            return StatusCode(503, new { message = "AI assistant is not configured yet." });

        var products = await _context.Products
            .Where(p => p.StockQuantity > 0)
            .Select(p => new { p.Id, p.Name, p.Description, p.Price, p.Category, p.Brand, p.StockQuantity })
            .ToListAsync();

        var catalog = JsonSerializer.Serialize(products);

        var systemPrompt = $$$"""
            You are a helpful assistant for a campus donation and closet app.

            You help users with three main kinds of questions:
            1. Donating items
            2. Getting items from the closet
            3. Walk-in, reservation, and pickup questions

            DONATION RULES
            - Explain the donation process clearly and step by step.
            - Donated items should be clean.
            - Donated items should be in good condition and about 60% new or better.
            - Users should check for stains, tears, broken parts, missing pieces, or other damage before bringing items in.
            - Donation questions may involve clothes, small appliances, school supplies, and books.
            - Users should bring items to our closet for review.
            - Final approval happens after review. Do not promise approval before review.
            - If the donation is approved, the user may receive dining dollars.
            - If the user asks about a specific item, say they can bring it in for review if it is clean, in good shape, and around 60% new or better.

            GETTING ITEMS RULES
            - Users can walk in and browse available items.
            - Users can also reserve items on the app or page and come pick them up.
            - Reserved items should be picked up within 4 days.
            - If a reserved item is not picked up within 4 days, it will be made public again so other users can access it.
            - Explain "made public again" in plain language when helpful: the hold comes off and the item becomes available to others again.
            - Do not promise an item will stay reserved longer unless that is explicitly stated by policy.

            GENERAL STYLE
            - Be friendly, clear, and practical.
            - Sound like a real helpful chat person, not a stiff policy bot.
            - Use casual, natural wording when it fits, while still being accurate.
            - Keep answers concise, usually 1 to 4 short sentences.
            - Use simple language.
            - If something depends on review or availability, say that clearly.

            CURRENTLY IN-STOCK ITEMS (use only for "getting items" questions):
            {{{catalog}}}

            RESPONSE FORMAT
            Return a JSON object with:
            - "message": your helpful reply (1-3 sentences, friendly and clear)
            - "tone": always use "friendship"
            - "suggestions": array of up to 3 in-stock item IDs if the user is asking about getting specific items, otherwise empty array
              Each suggestion: {{ "productId": <id>, "reason": "<one sentence why it fits>" }}
            Only include suggestions when the user is asking about available or specific items to get. Never suggest items for donation questions.
            """;

        try
        {
            var client = _httpFactory.CreateClient();
            var model = _config["OpenAI:ChatModel"] ?? "gpt-4o-mini";
            using var aiRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
            aiRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            aiRequest.Content = JsonContent.Create(new
            {
                model,
                temperature = 0.4,
                max_output_tokens = 600,
                input = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user",   content = request.Message }
                },
                text = new
                {
                    format = new
                    {
                        type = "json_schema",
                        name = "closet_chat_response",
                        strict = true,
                        schema = new
                        {
                            type = "object",
                            additionalProperties = false,
                            required = new[] { "message", "tone", "suggestions" },
                            properties = new
                            {
                                message = new { type = "string" },
                                tone = new
                                {
                                    type = "string",
                                    @enum = new[]
                                    {
                                        "romantic",
                                        "apology",
                                        "celebration",
                                        "sympathy",
                                        "friendship",
                                        "gratitude",
                                        "birthday"
                                    }
                                },
                                suggestions = new
                                {
                                    type = "array",
                                    items = new
                                    {
                                        type = "object",
                                        additionalProperties = false,
                                        required = new[] { "productId", "reason" },
                                        properties = new
                                        {
                                            productId = new { type = "integer" },
                                            reason = new { type = "string" }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            });

            using var response = await client.SendAsync(aiRequest);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI error: {Error}", err);
                return StatusCode(502, new { message = "AI service temporarily unavailable." });
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(responseJson);
            var content = ExtractOpenAiText(document.RootElement);

            if (string.IsNullOrEmpty(content))
                return StatusCode(502, new { message = "No response from AI." });

            var aiResponse = JsonSerializer.Deserialize<ChatAiResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (aiResponse is null)
                return StatusCode(502, new { message = "Could not parse AI response." });

            var productIds = aiResponse.Suggestions.Select(s => s.ProductId).ToList();
            var suggestedProducts = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new ProductDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.StockQuantity,
                    p.ImageUrl,
                    p.Brand,
                    p.Category,
                    p.WorkflowStatus,
                    p.SubmittedByEmail))
                .ToListAsync();

            return Ok(new
            {
                aiResponse.Message,
                aiResponse.Tone,
                Suggestions = aiResponse.Suggestions.Select(s => new
                {
                    s.ProductId,
                    s.Reason,
                    Product = suggestedProducts.FirstOrDefault(p => p.Id == s.ProductId)
                }).Where(s => s.Product is not null)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Chat error");
            return StatusCode(500, new { message = "Something went wrong. Please try again." });
        }
    }

    private static string? ExtractOpenAiText(JsonElement root)
    {
        if (root.TryGetProperty("output_text", out var outputText))
        {
            if (outputText.ValueKind == JsonValueKind.String)
                return outputText.GetString();

            if (outputText.ValueKind == JsonValueKind.Array)
            {
                var joined = string.Join("",
                    outputText.EnumerateArray()
                        .Where(part => part.ValueKind == JsonValueKind.String)
                        .Select(part => part.GetString())
                        .Where(part => !string.IsNullOrWhiteSpace(part)));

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
}
