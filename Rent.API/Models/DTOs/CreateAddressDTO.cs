namespace Rent.API.Models.DTOs
{
    public class CreateAddressDTO
    {
        public required string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public required string State { get; set; }
        public required string Country { get; set; }
        public required string PostalCode { get; set; }
    }
}
