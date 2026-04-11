namespace Skinet.Api.Data;

public static class DonationTimeSlots
{
    /// <summary>Drop-off windows at Renfrow (example weekly schedule — adjust as needed).</summary>
    public static readonly IReadOnlyList<string> All = new[]
    {
        "Monday, 10:00 AM – 12:00 PM",
        "Monday, 2:00 PM – 4:00 PM",
        "Wednesday, 10:00 AM – 12:00 PM",
        "Wednesday, 2:00 PM – 4:00 PM",
        "Friday, 10:00 AM – 12:00 PM"
    };
}
