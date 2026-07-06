namespace VillaSorrento.Domain.Entities;

public class Soba
{
    public long IdSoba { get; set; }
    public string Opis { get; set; } = string.Empty;
    public double Cena { get; set; }
    public string JedinicaMere { get; set; } = string.Empty;
    public bool Dostupna { get; set; }
    public string SlikaUrl { get; set; } = string.Empty;

    public long TipSobeId { get; set; }
    public TipSobe? TipSobe { get; set; }

    public ICollection<StavkaRezervacije> StavkeRezervacije { get; set; } = new List<StavkaRezervacije>();
}
