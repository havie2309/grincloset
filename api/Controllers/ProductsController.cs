using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Skinet.Api.Data;
using Skinet.Api.DTOs;
using Skinet.Api.Extensions;
using Skinet.Api.Models;
using Skinet.Api.Services;

namespace Skinet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ProductCacheService _cacheService;
    private readonly ProductImageSuggestionService _imageSuggestionService;
    private readonly IWebHostEnvironment _environment;

    public ProductsController(
        AppDbContext context,
        ProductCacheService cacheService,
        ProductImageSuggestionService imageSuggestionService,
        IWebHostEnvironment environment)
    {
        _context = context;
        _cacheService = cacheService;
        _imageSuggestionService = imageSuggestionService;
        _environment = environment;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetProducts(
        [FromQuery] string? search,
        [FromQuery] string? brand,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var shouldUseListCache =
            string.IsNullOrWhiteSpace(search) &&
            string.IsNullOrWhiteSpace(brand) &&
            string.IsNullOrWhiteSpace(category) &&
            !minPrice.HasValue &&
            !maxPrice.HasValue &&
            page == 1 &&
            pageSize == 10 &&
            string.IsNullOrWhiteSpace(sort);

        if (shouldUseListCache)
        {
            var cachedList = await _cacheService.GetAsync<object>("products:list");
            if (cachedList is not null)
                return Ok(cachedList);
        }

        var query = _context.Products
            .Where(p => p.WorkflowStatus == ProductWorkflowStatus.Live)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

        if (!string.IsNullOrWhiteSpace(brand))
            query = query.Where(p => p.Brand == brand);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var matchingCategories = ProductCategories.GetMatchingValues(category);
            query = query.Where(p => matchingCategories.Contains(p.Category));
        }

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        var totalCount = await query.CountAsync();

        query = sort?.Trim() switch
        {
            "priceAsc" => query.OrderBy(p => p.Price),
            "priceDesc" => query.OrderByDescending(p => p.Price),
            "name" => query.OrderBy(p => p.Name),
            _ => query.OrderBy(p => p.Id)
        };

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => ToProductDto(p))
            .ToListAsync();

        var response = new
        {
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            Data = products
        };

        if (shouldUseListCache)
        {
            await _cacheService.SetAsync("products:list", response);
        }

        return Ok(response);
    }

    [HttpGet("filters")]
    public async Task<ActionResult<object>> GetFilters()
    {
        var liveProducts = _context.Products.Where(p => p.WorkflowStatus == ProductWorkflowStatus.Live);

        var brands = await liveProducts
            .Select(p => p.Brand)
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct()
            .OrderBy(b => b)
            .ToListAsync();

        var categories = (await liveProducts
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .ToListAsync())
            .Select(ProductCategories.Normalize)
            .Distinct()
            .OrderBy(c => Array.IndexOf(ProductCategories.All, c))
            .ToList();

        return Ok(new
        {
            Brands = brands,
            Categories = categories
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole("Admin");
        var cacheKey = $"product:{id}";

        if (!isAdmin)
        {
            var cachedProduct = await _cacheService.GetAsync<ProductDto>(cacheKey);
            if (cachedProduct is not null)
                return Ok(cachedProduct);
        }

        var query = _context.Products.AsQueryable();
        if (!isAdmin)
            query = query.Where(p => p.WorkflowStatus == ProductWorkflowStatus.Live);

        var product = await query
            .Where(p => p.Id == id)
            .Select(p => ToProductDto(p))
            .FirstOrDefaultAsync();

        if (product == null) return NotFound();

        if (!isAdmin)
            await _cacheService.SetAsync(cacheKey, product);

        return Ok(product);
    }

    [Authorize]
    [HttpGet("my-submissions")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetMySubmissions()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized();

        var products = await _context.Products
            .Where(p => p.SubmittedByEmail == email)
            .OrderByDescending(p => p.Id)
            .Select(p => ToProductDto(p))
            .ToListAsync();

        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/submissions")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAdminSubmissions()
    {
        var products = await _context.Products
            .Where(p => p.WorkflowStatus != ProductWorkflowStatus.Live)
            .OrderByDescending(p => p.Id)
            .Select(p => ToProductDto(p))
            .ToListAsync();

        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl,
            Brand = dto.Brand,
            Category = ProductCategories.Normalize(dto.Category),
            WorkflowStatus = ProductWorkflowStatus.Live
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await ClearProductCache(product.Id);
        var result = ToProductDto(product);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, ProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return this.ApiError(StatusCodes.Status404NotFound, $"Product {id} was not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.ImageUrl = dto.ImageUrl;
        product.Brand = dto.Brand;
        product.Category = ProductCategories.Normalize(dto.Category);

        await _context.SaveChangesAsync();
        await ClearProductCache(product.Id);

        return Ok(ToProductDto(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("classify-image")]
    public async Task<ActionResult<ProductImageSuggestionDto>> ClassifyImage(IFormFile image, CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
            return BadRequest(new { message = "An image file is required." });

        using var memoryStream = new MemoryStream();
        await image.CopyToAsync(memoryStream, cancellationToken);

        var suggestion = await _imageSuggestionService.SuggestAsync(
            memoryStream.ToArray(),
            image.FileName,
            image.ContentType,
            cancellationToken);

        return Ok(suggestion);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("submit")]
    public async Task<ActionResult<ProductDto>> SubmitProduct(
        [FromForm] string? name,
        [FromForm] string? description,
        [FromForm] string? brand,
        [FromForm] string? category,
        IFormFile image,
        CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized();

        if (image is null || image.Length == 0)
            return BadRequest(new { message = "An image file is required." });

        var product = await CreateProductFromImage(
            image,
            name,
            description,
            brand,
            category,
            ProductWorkflowStatus.PendingReview,
            email,
            cancellationToken);

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, ToProductDto(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("admin-upload")]
    public async Task<ActionResult<ProductDto>> UploadAdminProduct(
        [FromForm] string? name,
        [FromForm] string? description,
        [FromForm] decimal? price,
        [FromForm] int? stockQuantity,
        [FromForm] string? brand,
        [FromForm] string? category,
        IFormFile image,
        CancellationToken cancellationToken)
    {
        if (image is null || image.Length == 0)
            return BadRequest(new { message = "An image file is required." });

        var product = await CreateProductFromImage(
            image,
            name,
            description,
            brand,
            category,
            ProductWorkflowStatus.Live,
            null,
            cancellationToken,
            price,
            stockQuantity);

        await ClearProductCache(product.Id);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, ToProductDto(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("admin/{id}/status")]
    public async Task<ActionResult<ProductDto>> UpdateWorkflowStatus(int id, [FromBody] ProductWorkflowUpdateDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return this.ApiError(StatusCodes.Status404NotFound, $"Product {id} was not found.");

        var nextStatus = dto.WorkflowStatus?.Trim() ?? string.Empty;
        if (!IsValidStatus(nextStatus))
            return this.ApiError(StatusCodes.Status400BadRequest, "That workflow status is not supported.");

        if (!CanTransition(product.WorkflowStatus, nextStatus))
            return this.ApiError(StatusCodes.Status400BadRequest, $"Cannot move from {product.WorkflowStatus} to {nextStatus}.");

        product.WorkflowStatus = nextStatus;
        await _context.SaveChangesAsync();
        await ClearProductCache(product.Id);

        return Ok(ToProductDto(product));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return this.ApiError(StatusCodes.Status404NotFound, $"Product {id} was not found.");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        await ClearProductCache(id);

        return NoContent();
    }

    private async Task<Product> CreateProductFromImage(
        IFormFile image,
        string? name,
        string? description,
        string? brand,
        string? category,
        string workflowStatus,
        string? submittedByEmail,
        CancellationToken cancellationToken,
        decimal? price = null,
        int? stockQuantity = null)
    {
        using var memoryStream = new MemoryStream();
        await image.CopyToAsync(memoryStream, cancellationToken);
        var imageBytes = memoryStream.ToArray();

        var suggestion = await _imageSuggestionService.SuggestAsync(
            imageBytes,
            image.FileName,
            image.ContentType,
            cancellationToken);

        var imageUrl = await SaveProductImage(image, imageBytes, cancellationToken);

        var product = new Product
        {
            Name = string.IsNullOrWhiteSpace(name) ? suggestion.Name : name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? suggestion.Description : description.Trim(),
            Price = price ?? 0m,
            StockQuantity = stockQuantity ?? 1,
            ImageUrl = imageUrl,
            Brand = string.IsNullOrWhiteSpace(brand) ? suggestion.Brand : brand.Trim(),
            Category = ProductCategories.Normalize(string.IsNullOrWhiteSpace(category) ? suggestion.Category : category.Trim()),
            WorkflowStatus = workflowStatus,
            SubmittedByEmail = submittedByEmail
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return product;
    }

    private async Task<string> SaveProductImage(IFormFile image, byte[] imageBytes, CancellationToken cancellationToken)
    {
        var uploadsRoot = Path.Combine(
            _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
            "uploads",
            "products");

        Directory.CreateDirectory(uploadsRoot);

        var extension = Path.GetExtension(image.FileName);
        if (string.IsNullOrWhiteSpace(extension))
            extension = ".jpg";

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsRoot, fileName);

        await System.IO.File.WriteAllBytesAsync(filePath, imageBytes, cancellationToken);
        return $"{Request.Scheme}://{Request.Host}/uploads/products/{fileName}";
    }

    private static bool IsValidStatus(string status) => status is
        ProductWorkflowStatus.PendingReview or
        ProductWorkflowStatus.ApprovedForDropoff or
        ProductWorkflowStatus.ReceivedPendingUpload or
        ProductWorkflowStatus.Live or
        ProductWorkflowStatus.Rejected;

    private static bool CanTransition(string currentStatus, string nextStatus)
    {
        if (currentStatus == nextStatus)
            return true;

        return currentStatus switch
        {
            ProductWorkflowStatus.PendingReview => nextStatus is ProductWorkflowStatus.ApprovedForDropoff or ProductWorkflowStatus.Rejected,
            ProductWorkflowStatus.ApprovedForDropoff => nextStatus is ProductWorkflowStatus.ReceivedPendingUpload or ProductWorkflowStatus.Rejected,
            ProductWorkflowStatus.ReceivedPendingUpload => nextStatus is ProductWorkflowStatus.Live or ProductWorkflowStatus.Rejected,
            ProductWorkflowStatus.Rejected => false,
            ProductWorkflowStatus.Live => false,
            _ => false
        };
    }

    private async Task ClearProductCache(int productId)
    {
        await _cacheService.RemoveAsync("products:list");
        await _cacheService.RemoveAsync($"product:{productId}");
    }

    private static ProductDto ToProductDto(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.StockQuantity,
        product.ImageUrl,
        product.Brand,
        ProductCategories.Normalize(product.Category),
        product.WorkflowStatus,
        product.SubmittedByEmail
    );
}
