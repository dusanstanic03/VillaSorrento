using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Domain.Repositories;

public interface IRezervacijaRepository : IRepository<Rezervacija>
{
    IEnumerable<Rezervacija> GetAllDetailed();
    IEnumerable<Rezervacija> GetByUserId(long userId);
    Rezervacija? GetDetailedById(long id);
}
