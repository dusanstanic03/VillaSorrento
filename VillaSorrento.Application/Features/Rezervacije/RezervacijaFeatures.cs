using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Rezervacije;

public record GetAllRezervacijeQuery : IRequest<List<RezervacijaDto>>;
public record GetRezervacijeByUserIdQuery(long UserId) : IRequest<List<RezervacijaDto>>;
public record GetRezervacijaByIdQuery(long Id) : IRequest<RezervacijaDto?>;
public record CreateRezervacijaCommand(long UserId, List<StavkaRezervacijeDto> Stavke) : IRequest<RezervacijaDto>;
public record CancelRezervacijaCommand(long Id) : IRequest<bool>;
public record AddPlacanjeCommand(long RezervacijaId, string Status, string NacinPlacanja, double Iznos, DateOnly DatumPlacanja) : IRequest<PlacanjeDto?>;

public class RezervacijaFeaturesHandler :
    IRequestHandler<GetAllRezervacijeQuery, List<RezervacijaDto>>,
    IRequestHandler<GetRezervacijeByUserIdQuery, List<RezervacijaDto>>,
    IRequestHandler<GetRezervacijaByIdQuery, RezervacijaDto?>,
    IRequestHandler<CreateRezervacijaCommand, RezervacijaDto>,
    IRequestHandler<CancelRezervacijaCommand, bool>,
    IRequestHandler<AddPlacanjeCommand, PlacanjeDto?>
{
    private readonly IUnitOfWork _uow;

    public RezervacijaFeaturesHandler(IUnitOfWork uow) => _uow = uow;

    public Task<List<RezervacijaDto>> Handle(GetAllRezervacijeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Rezervacije.GetAllDetailed().Select(DtoMapper.ToDto).ToList());

    public Task<List<RezervacijaDto>> Handle(GetRezervacijeByUserIdQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.Rezervacije.GetByUserId(request.UserId).Select(DtoMapper.ToDto).ToList());

    public Task<RezervacijaDto?> Handle(GetRezervacijaByIdQuery request, CancellationToken cancellationToken)
    {
        var rezervacija = _uow.Rezervacije.GetDetailedById(request.Id);
        return Task.FromResult(rezervacija is null ? null : DtoMapper.ToDto(rezervacija));
    }

    public Task<RezervacijaDto> Handle(CreateRezervacijaCommand request, CancellationToken cancellationToken)
    {
        var user = _uow.Users.GetById(request.UserId) ?? throw new InvalidOperationException("Korisnik ne postoji.");
        var rezervacija = new Rezervacija { User = user, DatumKreiranja = DateOnly.FromDateTime(DateTime.Today) };

        var rb = 1;
        foreach (var stavkaDto in request.Stavke)
        {
            var soba = _uow.Sobe.GetById(stavkaDto.SobaId) ?? throw new InvalidOperationException("Soba ne postoji.");
            var brojNoci = Math.Max(1, stavkaDto.DatumDo.DayNumber - stavkaDto.DatumOd.DayNumber);
            var usluge = stavkaDto.UslugaIds.Select(id => _uow.Usluge.GetById(id)).Where(x => x is not null).Cast<Usluga>().ToList();
            var gosti = stavkaDto.GostIds.Select(id => _uow.Gosti.GetById(id)).Where(x => x is not null).Cast<Gost>().ToList();
            var iznos = brojNoci * soba.Cena + usluge.Sum(x => x.Cena);

            rezervacija.StavkeRezervacije.Add(new StavkaRezervacije
            {
                Rb = stavkaDto.Rb == 0 ? rb : stavkaDto.Rb,
                DatumOd = stavkaDto.DatumOd,
                DatumDo = stavkaDto.DatumDo,
                Iznos = iznos,
                Soba = soba,
                Gosti = gosti,
                Usluge = usluge
            });
            rezervacija.Iznos += iznos;
            rb++;
        }

        _uow.Rezervacije.Add(rezervacija);
        _uow.SaveChanges();

        var saved = _uow.Rezervacije.GetDetailedById(rezervacija.IdRezervacija)!;
        return Task.FromResult(DtoMapper.ToDto(saved));
    }

    public Task<bool> Handle(CancelRezervacijaCommand request, CancellationToken cancellationToken)
    {
        var rezervacija = _uow.Rezervacije.GetById(request.Id);
        if (rezervacija is null) return Task.FromResult(false);
        _uow.Rezervacije.Remove(rezervacija);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }

    public Task<PlacanjeDto?> Handle(AddPlacanjeCommand request, CancellationToken cancellationToken)
    {
        var rezervacija = _uow.Rezervacije.GetById(request.RezervacijaId);
        if (rezervacija is null) return Task.FromResult<PlacanjeDto?>(null);

        var placanje = new Placanje
        {
            RezervacijaId = request.RezervacijaId,
            Status = request.Status,
            NacinPlacanja = request.NacinPlacanja,
            Iznos = request.Iznos,
            DatumPlacanja = request.DatumPlacanja
        };

        _uow.Placanja.Add(placanje);
        _uow.SaveChanges();
        return Task.FromResult<PlacanjeDto?>(DtoMapper.ToDto(placanje));
    }
}
