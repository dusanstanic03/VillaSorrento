namespace VillaSorrento.Domain.Entities;

public class Usluga
{
    public long IdUsluga { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public double Cena { get; set; }
    public bool Aktivna { get; set; }

    public ICollection<StavkaRezervacije> StavkeRezervacije { get; set; } = new List<StavkaRezervacije>();
}
