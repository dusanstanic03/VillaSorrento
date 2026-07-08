using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Sobe;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/sobe")]
public class SobeController : ControllerBase
{
    private readonly IMediator _mediator;

    public SobeController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllSobeQuery()));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _mediator.Send(new GetSobaByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("pretrazi-dostupne")]
    public async Task<IActionResult> GetDostupne([FromQuery] DateOnly datumOd, [FromQuery] DateOnly datumDo) =>
        Ok(await _mediator.Send(new GetDostupneSobeQuery(datumOd, datumDo)));

    [HttpPost]
    public async Task<IActionResult> Create(CreateSobaCommand request) => Ok(await _mediator.Send(request));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, SobaDto request)
    {
        var result = await _mediator.Send(new UpdateSobaCommand(id, request.Opis, request.Cena, request.JedinicaMere, request.Dostupna, request.TipSobeId, request.SlikaUrl));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            var deleted = await _mediator.Send(new DeleteSobaCommand(id));
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message }); 
        }
    }
}
