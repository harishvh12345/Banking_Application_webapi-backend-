using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Insurance_webapi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }

        public bool IsDisables { get; set; }
        public Role Role { get; set; }
        // Two-factor authentication properties
        public int TwoFactorCode { get; set; }
        public DateTime CodeExpiry { get; set; }
        // New Address properties
        // [Required]
        public string Address { get; set; }
        public string City { get; set; }
        [Range(100000, 999999, ErrorMessage = "Pincode should be a 6-digit number.")]
        public int Pincode { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public ICollection<PolicyModel> Policies { get; set; }
    }
    public enum Role
    {
        Admin,
        User,
        HelpDesk
    }
}
