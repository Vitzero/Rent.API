namespace Rent.API.Models
{
    public class Home
    {
        public long Id { get; set; }
        public decimal MonthlyRentPrice { get; set; }
        public decimal SellPrice { get; set; }
        public decimal TotalArea { get; set; }

        public long OwnerId { get; set; }
        public virtual Owner? Owner { get; set; }
        public long AddressId { get; set; }
        public virtual Address? Address { get; set; }
    }
}
