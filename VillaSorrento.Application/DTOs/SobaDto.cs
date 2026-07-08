namespace VillaSorrento.Application.DTOs;

public class SobaDto
{
    public long IdSoba { get; set; }
    public string Opis { get; set; } = string.Empty;
    public double Cena { get; set; }
    public string JedinicaMere { get; set; } = string.Empty;
    public bool Dostupna { get; set; }
    public long TipSobeId { get; set; }
    public string? TipSobeNaziv { get; set; }
    public string SlikaUrl { get; set; } = string.Empty;
}
