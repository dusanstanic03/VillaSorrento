using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Gosti;
using VillaSorrento.Application.Features.Proizvodi;

namespace VillaSorrento.API.Controllers
{
    [ApiController]
    [Route("api/proizvodi")]
    public class ProizvodiController : ControllerBase
    {
        private readonly IMediator _mediator;
    
        public ProizvodiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("azuriraj-proizvod/{Long : Id}")]
        public async Task<IActionResult> Update(long id, ProizvodDTO request)
        {
            var result = await _mediator.Send(new UpdateProizvodCommand(id, request.Naziv, request.Cena));
            return result is null ? NotFound() : Ok(result);
        }
    }
}
