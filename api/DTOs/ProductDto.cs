namespace Skinet.Api.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    string Brand,
    string Category,
    string WorkflowStatus = Skinet.Api.Models.ProductWorkflowStatus.Live,
    string? SubmittedByEmail = null
);
