using Rent.API.Models.DTOs;
using Rent.API.Repositories;

namespace Rent.API.Services
{
    public interface IOwnersService
    {
        Task CreateOwner(CreateOwnerDTO dto);
    }

    public class OwnersService : IOwnersService
    {
        private readonly IOwnersRepository _repository;

        public OwnersService(IOwnersRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateOwner(CreateOwnerDTO dto)
        {
            var isDtoValid = dto.IsValid();

            if (!isDtoValid) 
            {
                throw new Exception("algo deu errado, arrumamos o error-handling depois");
            }

            var owner = dto.ToEntity();

            await _repository.Create(owner);
        }
    }
}
