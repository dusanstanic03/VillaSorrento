using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Gosti;

public record GetAllGostiQuery : IRequest<List<GostDto>>;
public record CreateGostCommand(string Ime, string Prezime, string BrojIsprave, string BrojTelefona) : IRequest<GostDto>;
public record UpdateGostCommand(long Id, string Ime, string Prezime, string BrojIsprave, string BrojTelefona) : IRequest<GostDto?>;
public record DeleteGostCommand(long Id) : IRequest<bool>;

public class GostFeaturesHandler :
    IRequestHandler<GetAllGostiQuery, List<GostDto>>,
    IRequestHandler<CreateGostCommand, GostDto>,
    IRequestHandler<UpdateGostCommand, GostDto?>,
    IRequestHandler<DeleteGostCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public GostFeaturesHandler(IUnitOfWork uow) => _uow = uow;

    public Task<List<GostDto>> Handle(GetAllGostiQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Gosti.GetAll().Select(DtoMapper.ToDto).ToList());

    public Task<GostDto> Handle(CreateGostCommand request, CancellationToken cancellationToken)
    {
        var gost = new Gost { Ime = request.Ime, Prezime = request.Prezime, BrojIsprave = request.BrojIsprave, BrojTelefona = request.BrojTelefona };
        _uow.Gosti.Add(gost);
        _uow.SaveChanges();
        return Task.FromResult(DtoMapper.ToDto(gost));
    }

    public Task<GostDto?> Handle(UpdateGostCommand request, CancellationToken cancellationToken)
    {
        var gost = _uow.Gosti.GetById(request.Id);
        if (gost is null) return Task.FromResult<GostDto?>(null);
        gost.Ime = request.Ime;
        gost.Prezime = request.Prezime;
        gost.BrojIsprave = request.BrojIsprave;
        gost.BrojTelefona = request.BrojTelefona;
        _uow.SaveChanges();
        return Task.FromResult<GostDto?>(DtoMapper.ToDto(gost));
    }

    public Task<bool> Handle(DeleteGostCommand request, CancellationToken cancellationToken)
    {
        var gost = _uow.Gosti.GetById(request.Id);
        if (gost is null) return Task.FromResult(false);
        _uow.Gosti.Remove(gost);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }
}
