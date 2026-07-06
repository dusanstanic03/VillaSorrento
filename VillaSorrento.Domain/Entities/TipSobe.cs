namespace VillaSorrento.Domain.Entities;

public class TipSobe
{
    public long IdTipSobe { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public int Kapacitet { get; set; }

    public ICollection<Soba> Sobe { get; set; } = new List<Soba>();
}
