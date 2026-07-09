using VillaSorrento.Domain.Entities;
using VillaSorrento.Domain.Repositories;
using VillaSorrento.Infrastructure.Repositories;

namespace VillaSorrento.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly VillaSorrentoContext _context;
    private IRepository<User>? _users;
    private IRepository<TipSobe>? _tipoviSoba;
    private ISobaRepository? _sobe;
    private IRepository<Usluga>? _usluge;
    private IRepository<Gost>? _gosti;
    private IRezervacijaRepository? _rezervacije;
    private IRepository<Placanje>? _placanja;
    private IRepository<StavkaRezervacije>? _stavkeRezervacije;
    private IRepository<Proizvod>? _proizvodi;

    public UnitOfWork(VillaSorrentoContext context)
    {
        _context = context;
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<TipSobe> TipoviSoba => _tipoviSoba ??= new Repository<TipSobe>(_context);
    public ISobaRepository Sobe => _sobe ??= new SobaRepository(_context);
    public IRepository<Usluga> Usluge => _usluge ??= new Repository<Usluga>(_context);
    public IRepository<Gost> Gosti => _gosti ??= new Repository<Gost>(_context);
    public IRezervacijaRepository Rezervacije => _rezervacije ??= new RezervacijaRepository(_context);
    public IRepository<Placanje> Placanja => _placanja ??= new Repository<Placanje>(_context);
    public IRepository<StavkaRezervacije> StavkeRezervacije => _stavkeRezervacije ??= new Repository<StavkaRezervacije>(_context);
    public IRepository<Proizvod> Proizvodi => _proizvodi ??= new Repository<Proizvod>(_context);


    public int SaveChanges() => _context.SaveChanges();

    public void Dispose() => _context.Dispose();
}
