namespace VillaSorrento.Application.DTOs;

public class UslugaDto
{
    public long IdUsluga { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public double Cena { get; set; }
    public bool Aktivna { get; set; }
}
