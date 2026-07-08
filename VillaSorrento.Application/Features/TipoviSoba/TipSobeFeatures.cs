using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.TipoviSoba;

public record GetAllTipoviSobaQuery : IRequest<List<TipSobeDto>>;
public record CreateTipSobeCommand(string Naziv, string Opis, int Kapacitet) : IRequest<TipSobeDto>;
public record UpdateTipSobeCommand(long Id, string Naziv, string Opis, int Kapacitet) : IRequest<TipSobeDto?>;
public record DeleteTipSobeCommand(long Id) : IRequest<bool>;

public class TipSobeFeaturesHandler :
    IRequestHandler<GetAllTipoviSobaQuery, List<TipSobeDto>>,
    IRequestHandler<CreateTipSobeCommand, TipSobeDto>,
    IRequestHandler<UpdateTipSobeCommand, TipSobeDto?>,
    IRequestHandler<DeleteTipSobeCommand, bool>
{
    private readonly IUnitOfWork _uow;

    public TipSobeFeaturesHandler(IUnitOfWork uow) => _uow = uow;

    public Task<List<TipSobeDto>> Handle(GetAllTipoviSobaQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(_uow.TipoviSoba.GetAll().Select(DtoMapper.ToDto).ToList());

    public Task<TipSobeDto> Handle(CreateTipSobeCommand request, CancellationToken cancellationToken)
    {
        var tip = new TipSobe { Naziv = request.Naziv, Opis = request.Opis, Kapacitet = request.Kapacitet };
        _uow.TipoviSoba.Add(tip);
        _uow.SaveChanges();
        return Task.FromResult(DtoMapper.ToDto(tip));
    }

    public Task<TipSobeDto?> Handle(UpdateTipSobeCommand request, CancellationToken cancellationToken)
    {
        var tip = _uow.TipoviSoba.GetById(request.Id);
        if (tip is null) return Task.FromResult<TipSobeDto?>(null);
        tip.Naziv = request.Naziv;
        tip.Opis = request.Opis;
        tip.Kapacitet = request.Kapacitet;
        _uow.SaveChanges();
        return Task.FromResult<TipSobeDto?>(DtoMapper.ToDto(tip));
    }

    public Task<bool> Handle(DeleteTipSobeCommand request, CancellationToken cancellationToken)
    {
        var tip = _uow.TipoviSoba.GetById(request.Id);
        if (tip is null) return Task.FromResult(false);
        if (_uow.Sobe.Find(s => s.TipSobeId == request.Id).Any())
        {
            throw new InvalidOperationException("Tip sobe se ne moze obrisati jer postoje sobe koje su tog tipa");
        }
        _uow.TipoviSoba.Remove(tip);
        _uow.SaveChanges();
        return Task.FromResult(true);
    }
}
