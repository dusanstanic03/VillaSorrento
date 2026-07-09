namespace VillaSorrento.Domain.Entities;

public class Proizvod
{
    public long Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public double Cena { get; set; }

}