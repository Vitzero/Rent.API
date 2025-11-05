using Rent.API.Database;
using Rent.API.Models;

namespace Rent.API.Repositories
{
    public interface IOwnersRepository
    {
        Task Create(Owner owner);
    }
    public class OwnersRepository : IOwnersRepository
    {
        private readonly RentDbContext _context;

        public OwnersRepository(RentDbContext context)
        {
            _context = context;
        }

        public async Task Create(Owner owner)
        {
            _context.Owners.Add(owner);
            await _context.SaveChangesAsync();
        }
    }
}
