using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Insurance_webapi.Models
{
    public class PolicyModel
    {
        public int Id { get; set; }
        [Required]
        public string PolicyNumber { get; set; }
        // Foreign key to User
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public decimal SumInsured { get; set; } // Total insured amount
        [Range(0, double.MaxValue)]
        public decimal LastClaimed { get; set; } // Track last claimed amount
        [Required]
        [Range(0, double.MaxValue)]
        public decimal PremiumAmount { get; set; } // Premium amount per policy
        public DateTime ExpiryDate { get; set; }
        public string Status { get; set; } = "Pending"; // Default status
        [Required]
        [EnumDataType(typeof(PolicyType))]
        public PolicyType PolicyType { get; set; } // Either Premium or Basic

        public DateTime PolicyCreatedDate { get; set; }
        public bool IsDisables { get; set; }


        public InsuranceCategory InsuranceCategory { get; set; }
        // Navigation properties
        public PropertyDetails? PropertyDetails { get; set; }
        public VehicleDetails? VehicleDetails { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public ICollection<ClaimModel> Claims { get; set; }

    }
    public enum PolicyType
    {
        Premium = 0,
        Basic = 1
    }

    public enum InsuranceCategory
    {
        Housing = 0,
        Motor = 1
    }
}