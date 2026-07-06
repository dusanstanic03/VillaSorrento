namespace VillaSorrento.Domain.Entities;

public class Placanje
{
    public long IdPlacanje { get; set; }
    public string Status { get; set; } = string.Empty;
    public string NacinPlacanja { get; set; } = string.Empty;
    public double Iznos { get; set; }
    public DateOnly DatumPlacanja { get; set; }

    public long RezervacijaId { get; set; }
    public Rezervacija? Rezervacija { get; set; }
}
