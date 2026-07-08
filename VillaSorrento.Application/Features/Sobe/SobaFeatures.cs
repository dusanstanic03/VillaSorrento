using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Sobe;

public record GetAllSobeQuery : IRequest<List<SobaDto>>;
public record GetSobaByIdQuery(long Id) : IRequest<SobaDto?>;
public record GetDostupneSobeQuery(DateOnly DatumOd, DateOnly DatumDo) : IRequest<List<SobaDto>>;
public record CreateSobaCommand(string Opis, double Cena, string JedinicaMere, bool Dostupna, long TipSobeId, string SlikaUrl) : IRequest<SobaDto>;
public record UpdateSobaCommand(long Id, string Opis, double Cena, string JedinicaMere, bool Dostupna, long TipSobeId, string SlikaUrl) : IRequest<SobaDto?>;
public record DeleteSobaCommand(long Id) : IRequest<bool>;

public class SobaFeaturesHandler :
    IRequestHandler<GetAllSobeQuery, List<SobaDto>>,
    IRequestHandler<GetSobaByIdQuery, SobaDto?>,
    IRequestHandler<GetDostupneSobeQuery, List<SobaDto>>,
    IRequestHandler<CreateSobaCommand, SobaDto>,
    IRequestHandler<UpdateSobaCommand, SobaDto?>,
    IRequestHandler<DeleteSobaCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public SobaFeaturesHandler(IUnitOfWork uow) => _uow = uow;

    public Task<List<SobaDto>> Handle(GetAllSobeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Sobe.GetAllWithTip().Select(DtoMapper.ToDto).ToList());

    public Task<SobaDto?> Handle(GetSobaByIdQuery request, CancellationToken cancellationToken)
    {
        var soba = _uow.Sobe.GetAllWithTip().FirstOrDefault(x => x.IdSoba == request.Id);
        return Task.FromResult(soba is null ? null : DtoMapper.ToDto(soba));
    }

    public Task<List<SobaDto>> Handle(GetDostupneSobeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Sobe.GetDostupne(request.DatumOd, request.DatumDo).Select(DtoMapper.ToDto).ToList());

    public Task<SobaDto> Handle(CreateSobaCommand request, CancellationToken cancellationToken)
    {
        var soba = new Soba { Opis = request.Opis, Cena = request.Cena, JedinicaMere = request.JedinicaMere, Dostupna = request.Dostupna, TipSobeId = request.TipSobeId, SlikaUrl = request.SlikaUrl };
        _uow.Sobe.Add(soba);
        _uow.SaveChanges();
        return Task.FromResult(DtoMapper.ToDto(soba));
    }

    public Task<SobaDto?> Handle(UpdateSobaCommand request, CancellationToken cancellationToken)
    {
        var soba = _uow.Sobe.GetById(request.Id);
        if (soba is null) return Task.FromResult<SobaDto?>(null);
        soba.Opis = request.Opis;
        soba.Cena = request.Cena;
        soba.JedinicaMere = request.JedinicaMere;
        soba.Dostupna = request.Dostupna;
        soba.TipSobeId = request.TipSobeId;
        soba.SlikaUrl = request.SlikaUrl;
        _uow.SaveChanges();
        return Task.FromResult<SobaDto?>(DtoMapper.ToDto(soba));
    }

    public Task<bool> Handle(DeleteSobaCommand request, CancellationToken cancellationToken)
    {
        var soba = _uow.Sobe.GetById(request.Id);
        if (soba is null) return Task.FromResult(false);

        if (_uow.StavkeRezervacije.Find(st => st.SobaId == request.Id).Any())
        {
            throw new InvalidOperationException("Soba se ne moze obrisati jer postoji u stavci rezervacije.");
        }

        _uow.Sobe.Remove(soba);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }
}
