namespace VillaSorrento.Application.DTOs;

public class UserDto
{
    public long IdUser { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Uloga { get; set; } = string.Empty;
    public string BrojIsprave { get; set; } = string.Empty;
    public string BrojTelefona { get; set; } = string.Empty;
}

public class UserRegistracijaDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string BrojIsprave { get; set; } = string.Empty;
    public string BrojTelefona { get; set; } = string.Empty;
}

public class UserPrijavaDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
