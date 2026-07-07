using Microsoft.EntityFrameworkCore;
using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;

namespace VillaSorrento.Infrastructure.Repositories;

public class SobaRepository : Repository<Soba>, ISobaRepository
{
    public SobaRepository(VillaSorrentoContext context) : base(context)
    {
    }

    public IEnumerable<Soba> GetAllWithTip() =>
        Context.Sobe.Include(x => x.TipSobe).ToList();

    public IEnumerable<Soba> GetDostupne(DateOnly datumOd, DateOnly datumDo) =>
        Context.Sobe
            .Include(x => x.TipSobe)
            .Where(soba => soba.Dostupna && !soba.StavkeRezervacije.Any(stavka =>
                datumOd < stavka.DatumDo && datumDo > stavka.DatumOd))
            .ToList();
}
