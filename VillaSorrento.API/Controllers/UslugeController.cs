using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Usluge;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/usluge")]
public class UslugeController : ControllerBase
{
    private readonly IMediator _mediator;

    public UslugeController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllUslugeQuery()));

    [HttpGet("aktivne")]
    public async Task<IActionResult> GetAktivne() => Ok(await _mediator.Send(new GetAktivneUslugeQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateUslugaCommand request) => Ok(await _mediator.Send(request));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, UslugaDto request)
    {
        var result = await _mediator.Send(new UpdateUslugaCommand(id, request.Naziv, request.Opis, request.Cena, request.Aktivna));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _mediator.Send(new DeleteUslugaCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}
