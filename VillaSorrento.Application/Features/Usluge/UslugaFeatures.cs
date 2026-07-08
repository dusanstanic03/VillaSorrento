using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Usluge;

public record GetAllUslugeQuery : IRequest<List<UslugaDto>>;
public record GetAktivneUslugeQuery : IRequest<List<UslugaDto>>;
public record CreateUslugaCommand(string Naziv, string Opis, double Cena, bool Aktivna) : IRequest<UslugaDto>;
public record UpdateUslugaCommand(long Id, string Naziv, string Opis, double Cena, bool Aktivna) : IRequest<UslugaDto?>;
public record DeleteUslugaCommand(long Id) : IRequest<bool>;

public class UslugaFeaturesHandler :
    IRequestHandler<GetAllUslugeQuery, List<UslugaDto>>,
    IRequestHandler<GetAktivneUslugeQuery, List<UslugaDto>>,
    IRequestHandler<CreateUslugaCommand, UslugaDto>,
    IRequestHandler<UpdateUslugaCommand, UslugaDto?>,
    IRequestHandler<DeleteUslugaCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public UslugaFeaturesHandler(IUnitOfWork uow) => _uow = uow;

    public Task<List<UslugaDto>> Handle(GetAllUslugeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Usluge.GetAll().Select(DtoMapper.ToDto).ToList());

    public Task<List<UslugaDto>> Handle(GetAktivneUslugeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Usluge.Find(x => x.Aktivna).Select(DtoMapper.ToDto).ToList());

    public Task<UslugaDto> Handle(CreateUslugaCommand request, CancellationToken cancellationToken)
    {
        var usluga = new Usluga { Naziv = request.Naziv, Opis = request.Opis, Cena = request.Cena, Aktivna = request.Aktivna };
        _uow.Usluge.Add(usluga);
        _uow.SaveChanges();
        return Task.FromResult(DtoMapper.ToDto(usluga));
    }

    public Task<UslugaDto?> Handle(UpdateUslugaCommand request, CancellationToken cancellationToken)
    {
        var usluga = _uow.Usluge.GetById(request.Id);
        if (usluga is null) return Task.FromResult<UslugaDto?>(null);
        usluga.Naziv = request.Naziv;
        usluga.Opis = request.Opis;
        usluga.Cena = request.Cena;
        usluga.Aktivna = request.Aktivna;
        _uow.SaveChanges();
        return Task.FromResult<UslugaDto?>(DtoMapper.ToDto(usluga));
    }

    public Task<bool> Handle(DeleteUslugaCommand request, CancellationToken cancellationToken)
    {
        var usluga = _uow.Usluge.GetById(request.Id);
        if (usluga is null) return Task.FromResult(false);
        _uow.Usluge.Remove(usluga);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }
}
