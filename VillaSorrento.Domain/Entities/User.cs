namespace VillaSorrento.Domain.Entities;

public class User
{
    public long IdUser { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Uloga { get; set; } = string.Empty;
    public string BrojIsprave { get; set; } = string.Empty;
    public string BrojTelefona { get; set; } = string.Empty;

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
