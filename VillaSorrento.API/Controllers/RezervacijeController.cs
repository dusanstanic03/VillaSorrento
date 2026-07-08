using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Rezervacije;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/rezervacije")]
public class RezervacijeController : ControllerBase
{
    private readonly IMediator _mediator;

    public RezervacijeController(IMediator mediator) => _mediator = mediator;

    [HttpPost("{userId:long}")]
    public async Task<IActionResult> Create(long userId, List<StavkaRezervacijeDto> stavke)
    {
        var result = await _mediator.Send(new CreateRezervacijaCommand(userId, stavke));
        return CreatedAtAction(nameof(GetById), new { id = result.IdRezervacija }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllRezervacijeQuery()));

    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetByUserId(long userId) => Ok(await _mediator.Send(new GetRezervacijeByUserIdQuery(userId)));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _mediator.Send(new GetRezervacijaByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Cancel(long id)
    {
        var deleted = await _mediator.Send(new CancelRezervacijaCommand(id));
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{rezervacijaId:long}/placanja")]
    public async Task<IActionResult> AddPayment(long rezervacijaId, PlacanjeDto request)
    {
        var result = await _mediator.Send(new AddPlacanjeCommand(rezervacijaId, request.Status, request.NacinPlacanja, request.Iznos, request.DatumPlacanja));
        return result is null ? NotFound() : Ok(result);
    }
}
