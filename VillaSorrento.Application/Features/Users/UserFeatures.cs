using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Users;

public record GetAllUsersQuery : IRequest<List<UserDto>>;
public record LoginUserCommand(string Username, string Password) : IRequest<UserDto?>;
public record RegisterUserCommand(string Username, string Password, string BrojIsprave, string BrojTelefona) : IRequest<UserDto>;
public record CreateUserByAdminCommand(string Username, string Password, string BrojIsprave, string BrojTelefona, string Uloga) : IRequest<UserDto>;
public record UpdateUserCommand(long Id, string Username, string Uloga, string BrojIsprave, string BrojTelefona) : IRequest<UserDto?>;
public record DeleteUserCommand(long Id) : IRequest<bool>;

public class UserFeaturesHandler :
    IRequestHandler<GetAllUsersQuery, List<UserDto>>,
    IRequestHandler<LoginUserCommand, UserDto?>,
    IRequestHandler<RegisterUserCommand, UserDto>,
    IRequestHandler<CreateUserByAdminCommand, UserDto>,
    IRequestHandler<UpdateUserCommand, UserDto?>,
    IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public UserFeaturesHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Users.GetAll().Select(DtoMapper.ToDto).ToList());

    public Task<UserDto?> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = _uow.Users.Find(x => x.Username == request.Username && x.Password == request.Password).FirstOrDefault();
        return Task.FromResult(user is null ? null : DtoMapper.ToDto(user));
    }

    public Task<UserDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken) =>
        CreateUser(request.Username, request.Password, request.BrojIsprave, request.BrojTelefona, "klijent");

    public Task<UserDto> Handle(CreateUserByAdminCommand request, CancellationToken cancellationToken) =>
        CreateUser(request.Username, request.Password, request.BrojIsprave, request.BrojTelefona, request.Uloga);

    public Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = _uow.Users.GetById(request.Id);
        if (user is null)
        {
            return Task.FromResult<UserDto?>(null);
        }

        user.Username = request.Username;
        user.Uloga = request.Uloga;
        user.BrojIsprave = request.BrojIsprave;
        user.BrojTelefona = request.BrojTelefona;
        _uow.SaveChanges();

        return Task.FromResult<UserDto?>(DtoMapper.ToDto(user));
    }

    public Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = _uow.Users.GetById(request.Id);
        if (user is null)
        {
            return Task.FromResult(false);
        }

        if (_uow.Rezervacije.Find(r => r.UserId == request.Id).Any())
        {
            throw new InvalidOperationException("User se ne moze obrisati jer postoje rezervacije vezane za tog user-a.");
        }

        _uow.Users.Remove(user);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }

    private Task<UserDto> CreateUser(string username, string password, string brojIsprave, string brojTelefona, string uloga)
    {
        if (_uow.Users.Find(x => x.Username == username).Any())
        {
            throw new InvalidOperationException("Korisnicko ime vec postoji.");
        }

        var user = new User
        {
            Username = username,
            Password = password,
            Uloga = uloga,
            BrojIsprave = brojIsprave,
            BrojTelefona = brojTelefona
        };

        _uow.Users.Add(user);
        _uow.SaveChanges();
        return Task.FromResult(DtoMapper.ToDto(user));
    }
}
