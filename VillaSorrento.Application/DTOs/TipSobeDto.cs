namespace VillaSorrento.Application.DTOs;

public class TipSobeDto
{
    public long IdTipSobe { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public int Kapacitet { get; set; }
}
