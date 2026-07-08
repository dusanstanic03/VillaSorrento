namespace VillaSorrento.Application.DTOs;

public class RezervacijaDto
{
    public long IdRezervacija { get; set; }
    public double Iznos { get; set; }
    public DateOnly DatumKreiranja { get; set; }
    public long UserId { get; set; }
    public string? Username { get; set; }
    public List<StavkaRezervacijeDto> StavkeRezervacije { get; set; } = new();
    public List<PlacanjeDto> Placanja { get; set; } = new();
}
