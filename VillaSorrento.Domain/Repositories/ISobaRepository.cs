using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Domain.Repositories;

public interface ISobaRepository : IRepository<Soba>
{
    IEnumerable<Soba> GetAllWithTip();
    IEnumerable<Soba> GetDostupne(DateOnly datumOd, DateOnly datumDo);
}
