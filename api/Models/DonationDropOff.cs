namespace Skinet.Api.Models;

public class DonationDropOff
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string TimeSlot { get; set; } = null!;
    public string? Note { get; set; }
    public int? UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
