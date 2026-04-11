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
            .Select(p => new { p.Id, p.Name, p.Description, p.Price, p.Category, p.Brand })
            .ToListAsync();

        var catalog = JsonSerializer.Serialize(products);

        var prompt = $$"""
            You are a warm, friendly style assistant for Squirrel Closet, a modern fashion boutique.
            Help customers find the right pieces based on fit, occasion, color preferences, and budget.

            Our current in-stock catalog:
            {{catalog}}

            Customer message: {{request.Message}}

            Respond with a JSON object in this exact structure:
            {
              "message": "A warm 2-3 sentence personal response explaining your suggestions and how to wear them",
              "tone": "one of: romantic, apology, celebration, sympathy, friendship, gratitude, birthday",
              "suggestions": [
                { "productId": 1, "reason": "Short reason why this fits (1 sentence)" }
              ]
            }

            Rules:
            - Suggest 1 to 3 products only
            - Only suggest products from the catalog above
            - Respect any budget the customer mentions
            - Match tone to the occasion
            - Mention styling or fit guidance when it helps
            - Be warm and personal, not generic
            - Return only valid JSON with no markdown, no code blocks
            """;

        try
        {
            var client = _httpFactory.CreateClient();
            var model = _config["OpenAI:ChatModel"] ?? "gpt-5.4-mini";
            using var aiRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
            aiRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            aiRequest.Content = JsonContent.Create(new
            {
                model,
                temperature = 0.75,
                max_output_tokens = 600,
                input = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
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
