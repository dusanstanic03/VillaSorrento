using MediatR;
using Microsoft.AspNetCore.Mvc;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Users;

namespace VillaSorrento.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserRegistracijaDto request)
    {
        var result = await _mediator.Send(new RegisterUserCommand(request.Username, request.Password, request.BrojIsprave, request.BrojTelefona));
        return CreatedAtAction(nameof(GetAll), result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UserPrijavaDto request)
    {
        var result = await _mediator.Send(new LoginUserCommand(request.Username, request.Password));
        return result is null ? Unauthorized() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _mediator.Send(new GetAllUsersQuery()));

    [HttpPost("admin/create")]
    public async Task<IActionResult> CreateByAdmin(CreateUserByAdminCommand request)
    {
        var result = await _mediator.Send(request);
        return CreatedAtAction(nameof(GetAll), result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, UserDto request)
    {
        var result = await _mediator.Send(new UpdateUserCommand(id, request.Username, request.Uloga, request.BrojIsprave, request.BrojTelefona));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            var deleted = await _mediator.Send(new DeleteUserCommand(id));
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }


    }
}
