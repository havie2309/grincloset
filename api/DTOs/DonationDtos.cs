using System.ComponentModel.DataAnnotations;

namespace Skinet.Api.DTOs;

public class CreateDonationDropOffDto
{
    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string TimeSlot { get; set; } = null!;

    [MaxLength(2000)]
    public string? Note { get; set; }
}

public record DonationDropOffCreatedDto(int Id, string Message);

public record DonationTimeSlotsDto(IReadOnlyList<string> Slots);
