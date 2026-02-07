namespace Insurance_webapi.Models
{
    public class VehicleDetails
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public string VehicleType { get; set; } // "Bike" or "Car"
        public string RegistrationNumber { get; set; }

        public string Manufacturer { get; set; }
        public string Model { get; set; }
        // public decimal InsuredAmount { get; set; }
        // Navigation property
        public PolicyModel Policy { get; set; }
    }
}
