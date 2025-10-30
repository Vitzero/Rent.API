namespace Rent.API.Models
{
    public class Client
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public virtual User? User { get; set; }
    }
}
