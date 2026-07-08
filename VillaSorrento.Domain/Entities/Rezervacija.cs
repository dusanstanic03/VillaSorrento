namespace VillaSorrento.Domain.Entities;

public class Rezervacija
{
    public long IdRezervacija { get; set; }
    public double Iznos { get; set; }
    public DateOnly DatumKreiranja { get; set; }

    public long UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Placanje> Placanja { get; set; } = new List<Placanje>();
    public ICollection<StavkaRezervacije> StavkeRezervacije { get; set; } = new List<StavkaRezervacije>();
}
