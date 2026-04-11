namespace Skinet.Api.Models;

public static class ProductWorkflowStatus
{
    public const string PendingReview = "PendingReview";
    public const string ApprovedForDropoff = "ApprovedForDropoff";
    public const string ReceivedPendingUpload = "ReceivedPendingUpload";
    public const string Live = "Live";
    public const string Rejected = "Rejected";
}
