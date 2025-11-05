using Microsoft.AspNetCore.Mvc;
using Rent.API.Models.DTOs;
using Rent.API.Services;

namespace Rent.API.Controllers
{
    [ApiController]
    [Route("api/owners")]
    public class OwnersController : ControllerBase
    {
        private readonly IOwnersService _service;

        public OwnersController(IOwnersService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOwner([FromBody] CreateOwnerDTO dto)
        {
            await _service.CreateOwner(dto);

            return NoContent();
        }
    }
}
