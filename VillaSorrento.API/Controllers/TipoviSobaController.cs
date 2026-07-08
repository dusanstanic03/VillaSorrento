using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.TipoviSoba;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/tipovi-soba")]
public class TipoviSobaController : ControllerBase
{
    private readonly IMediator _mediator;

    public TipoviSobaController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllTipoviSobaQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateTipSobeCommand request) => Ok(await _mediator.Send(request));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, TipSobeDto request)
    {
        var result = await _mediator.Send(new UpdateTipSobeCommand(id, request.Naziv, request.Opis, request.Kapacitet));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            var deleted = await _mediator.Send(new DeleteTipSobeCommand(id));
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {

            return BadRequest(new { message = ex.Message });
        }
    }
}
