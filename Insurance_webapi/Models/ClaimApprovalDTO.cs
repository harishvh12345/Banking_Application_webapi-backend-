namespace Insurance_webapi.Models
{
    public class ClaimApprovalDTO
    {
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; } // Nullable to allow for null when approved
    }
}