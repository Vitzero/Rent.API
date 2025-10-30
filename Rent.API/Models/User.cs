namespace Rent.API.Models
{
    public class User
    {
        public long Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Document { get; set; }
    }
}
