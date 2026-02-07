namespace Insurance_webapi.Models
{
    public class PropertyDetails
    {
        public int Id { get; set; }
        public int PolicyId { get; set; }
        public decimal PropertyWorth { get; set; }
        public string PropertyType { get; set; }
        public string Address { get; set; }
        public int AreaInSqFt { get; set; }

        public int Pincode { get; set; }
        //  public decimal InsuredAmount { get; set; }
        public PolicyModel Policy { get; set; }
    }
}
