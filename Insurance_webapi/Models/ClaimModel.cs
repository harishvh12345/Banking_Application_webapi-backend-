using System.ComponentModel.DataAnnotations.Schema;

namespace Insurance_webapi.Models
{
    public class ClaimModel
    {
        public int Id { get; set; }
        // Foreign key to PolicyModel
        public int PolicyId { get; set; }
        [ForeignKey("PolicyId")]
        public PolicyModel Policy { get; set; }
        public DateTime ClaimDate { get; set; }
        public decimal ClaimAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Default status
        public string Remarks { get; set; }

        public string? RejectedReason { get; set; }
    }
}
