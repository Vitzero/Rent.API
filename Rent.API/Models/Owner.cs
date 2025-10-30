namespace Rent.API.Models
{
    public class Owner
    {
        public long Id { get; set; }
        public required string CompanyName { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Document { get; set; }

        public long UserId { get; set; }
        public virtual User? User { get; set; }
        public long AddressId { get; set; }
        public virtual Address? Address { get; set; }

    }
}
