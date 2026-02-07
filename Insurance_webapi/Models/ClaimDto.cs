
using System.ComponentModel.DataAnnotations;
using Insurance_webapi.Models;

namespace Insurance_webapi.Models
{
    public class ClaimDto
    {
        public int PolicyId { get; set; }
        public DateTime ClaimDate { get; set; }
        public decimal ClaimAmount { get; set; }
        public string Remarks { get; set; }
    }
    public enum ClaimSortOption
    {
        DateAscending,
        DateDescending,
        AlphabeticalByStatus,
        AlphabeticalByRemarks,
        FirstInFirstOut // Oldest claim first
    }
    public class UpdatePolicyDto
    {
        public string PolicyNumber { get; set; }
        public decimal SumInsured { get; set; }
        public decimal Premium { get; set; }
        public DateTime ExpiryDate { get; set; }

        public string PolicyType { get; set; }

    }

    public class PolicyDto
    {
        // public string PolicyNumber { get; set; }
        public int UserId { get; set; }
        public decimal SumInsured { get; set; }
        public decimal Premium { get; set; } = 0;
        // public DateTime ExpiryDate { get; set; }
        public DateTime PolicyCreatedDate { get; set; }

        public PropertyDetailsDTO? PropertyDetails { get; set; }
        public VehicleDetailsDTO? VehicleDetails { get; set; }
        public InsuranceCategory InsuranceCategory { get; set; }

        public PolicyType PolicyType { get; set; } // Either Premium or Basic


    }

    public class PropertyDetailsDTO
    {
        public decimal PropertyWorth { get; set; }
        public string PropertyType { get; set; }
        public string Address { get; set; }
        public int AreaInSqFt { get; set; }

        public int Pincode { get; set; }

    }

    public class VehicleDetailsDTO
    {
        public string VehicleType { get; set; } // "Bike" or "Car"
        public string RegistrationNumber { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
    }
    public enum PolicyType1
    {
        Premium,
        Basic
    }
}




