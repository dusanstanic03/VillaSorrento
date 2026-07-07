namespace VillaSorrento.Application.DTOs;

public class GostDto
{
    public long IdGost { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;
    public string BrojIsprave { get; set; } = string.Empty;
    public string BrojTelefona { get; set; } = string.Empty;
}
