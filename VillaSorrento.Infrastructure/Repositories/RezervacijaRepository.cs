using Microsoft.EntityFrameworkCore;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Infrastructure.Repositories;

public class RezervacijaRepository : Repository<Rezervacija>, IRezervacijaRepository
{
    public RezervacijaRepository(VillaSorrentoContext context) : base(context)
    {
    }

    public IEnumerable<Rezervacija> GetAllDetailed() => DetailedQuery().ToList();

    public IEnumerable<Rezervacija> GetByUserId(long userId) => DetailedQuery()
        .Where(x => x.UserId == userId)
        .ToList();

    public Rezervacija? GetDetailedById(long id) => DetailedQuery()
        .FirstOrDefault(x => x.IdRezervacija == id);

    private IQueryable<Rezervacija> DetailedQuery() => Context.Rezervacije
        .Include(x => x.User)
        .Include(x => x.Placanja)
        .Include(x => x.StavkeRezervacije)
            .ThenInclude(x => x.Soba)
        .Include(x => x.StavkeRezervacije)
            .ThenInclude(x => x.Gosti)
        .Include(x => x.StavkeRezervacije)
            .ThenInclude(x => x.Usluge);
}
