using System.ComponentModel.DataAnnotations.Schema;

namespace Insurance_webapi.Models
{
    public class ClaimHistoryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PolicyId { get; set; }
        public string PolicyNumber { get; set; }
        public PolicyType PolicyType { get; set; }
        public DateTime ClaimDate { get; set; }
        public decimal ClaimAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Default status
        public string Remarks { get; set; }
        public string? RejectedReason { get; set; }
    }
}
