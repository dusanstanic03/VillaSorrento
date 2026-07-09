using MediatR;
using VillaSorrento.Application.DTOs;
using VillaSorrento.Application.Features.Gosti;
using VillaSorrento.Application.Mapping;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Application.Features.Proizvodi;

public record UpdateProizvodCommand(long Id, string naziv, double cena) : IRequest<ProizvodDTO?>;

public class ProizvodFeaturesHandler :
    IRequestHandler<UpdateProizvodCommand, ProizvodDTO?>
{
    private readonly IUnitOfWork _uow;

    public ProizvodFeaturesHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<ProizvodDTO?> Handle(UpdateProizvodCommand request, CancellationToken cancellationToken)
    {
        var proizvod = _uow.Proizvodi.GetById(request.Id);
        if (proizvod is null) return Task.FromResult<ProizvodDTO?>(null);
        proizvod.Naziv = request.naziv;
        proizvod.Cena = request.cena;
        _uow.SaveChanges();
        return Task.FromResult<ProizvodDTO?>(DtoMapper.ToDto(proizvod));
    }

}

