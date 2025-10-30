using Microsoft.EntityFrameworkCore;
using Rent.API.Database.Configurations;
using Rent.API.Models;

namespace Rent.API.Database
{
    public class RentDbContext : DbContext
    {
        public RentDbContext(DbContextOptions<RentDbContext> options) : base(options) { }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Home> Homes { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HomeTypeConfiguration).Assembly);
        }
    }
}
