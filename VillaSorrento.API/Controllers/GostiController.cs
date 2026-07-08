using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Gosti;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/gosti")]
public class GostiController : ControllerBase
{
    private readonly IMediator _mediator;

    public GostiController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllGostiQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateGostCommand request) => Ok(await _mediator.Send(request));

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, GostDto request)
    {
        var result = await _mediator.Send(new UpdateGostCommand(id, request.Ime, request.Prezime, request.BrojIsprave, request.BrojTelefona));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _mediator.Send(new DeleteGostCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}
