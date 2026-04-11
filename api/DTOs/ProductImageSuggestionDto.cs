namespace Skinet.Api.DTOs;

public record ProductImageSuggestionDto(
    string Name,
    string Description,
    string Category,
    string Brand,
    string Section,
    double Confidence,
    string Reasoning
);
