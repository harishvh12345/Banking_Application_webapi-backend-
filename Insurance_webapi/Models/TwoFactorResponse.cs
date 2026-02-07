using System.Data;

namespace Insurance_webapi.Models
{
    public class TwoFactorResponse
    {
        public string Token { get; set; }
        public DateTime TokenExpiry { get; set; }
        public string TwoFactorCode { get; set; } // This should be present
        public int Uid { get; set; }
        public Role URole { get; set; }
    }
    public class ValidateTwoFactorModel
    {
        public string Email { get; set; }
        public string Code { get; set; }
    }
}
