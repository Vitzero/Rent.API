namespace Rent.API.Models.DTOs
{
    public class CreateUserDTO
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Document { get; set; }


        public bool IsValid()
        {
            // TODO: implementar depois
            return true;
        }
    }

}
