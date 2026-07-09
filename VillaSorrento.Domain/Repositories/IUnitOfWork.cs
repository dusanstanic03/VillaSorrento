using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Domain.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<TipSobe> TipoviSoba { get; }
    ISobaRepository Sobe { get; }
    IRepository<Usluga> Usluge { get; }
    IRepository<Gost> Gosti { get; }
    IRezervacijaRepository Rezervacije { get; }
    IRepository<Placanje> Placanja { get; }
    IRepository<StavkaRezervacije> StavkeRezervacije { get; }
    IRepository<Proizvod> Proizvodi { get; }

    int SaveChanges();
}
