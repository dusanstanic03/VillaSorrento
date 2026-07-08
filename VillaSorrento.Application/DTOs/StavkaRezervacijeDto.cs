namespace VillaSorrento.Application.DTOs;

public class StavkaRezervacijeDto
{
    public long Id { get; set; }
    public int Rb { get; set; }
    public DateOnly DatumOd { get; set; }
    public DateOnly DatumDo { get; set; }
    public double Iznos { get; set; }
    public long SobaId { get; set; }
    public string? SobaOpis { get; set; }
    public List<long> GostIds { get; set; } = new();
    public List<long> UslugaIds { get; set; } = new();
}
