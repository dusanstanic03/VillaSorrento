namespace VillaSorrento.Domain.Entities;

public class StavkaRezervacije
{
    public long Id { get; set; }
    public int Rb { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public double Iznos { get; set; }

    public long RezervacijaId { get; set; }
    public Rezervacija? Rezervacija { get; set; }

    public long SobaId { get; set; }
    public Soba? Soba { get; set; }

    public ICollection<Gost> Gosti { get; set; } = new List<Gost>();
    public ICollection<Usluga> Usluge { get; set; } = new List<Usluga>();
}
