using VillaSorrento.Application.DTOs;
using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Application.Mapping;

public static class DtoMapper
{
    public static UserDto ToDto(User user) => new()
    {
        IdUser = user.IdUser,
        Username = user.Username,
        Uloga = user.Uloga,
        BrojIsprave = user.BrojIsprave,
        BrojTelefona = user.BrojTelefona
    };

    public static TipSobeDto ToDto(TipSobe tip) => new()
    {
        IdTipSobe = tip.IdTipSobe,
        Naziv = tip.Naziv,
        Opis = tip.Opis,
        Kapacitet = tip.Kapacitet
    };

    public static SobaDto ToDto(Soba soba) => new()
    {
        IdSoba = soba.IdSoba,
        Opis = soba.Opis,
        Cena = soba.Cena,
        JedinicaMere = soba.JedinicaMere,
        Dostupna = soba.Dostupna,
        TipSobeId = soba.TipSobeId,
        TipSobeNaziv = soba.TipSobe?.Naziv,
        SlikaUrl = soba.SlikaUrl
    };

    public static UslugaDto ToDto(Usluga usluga) => new()
    {
        IdUsluga = usluga.IdUsluga,
        Naziv = usluga.Naziv,
        Opis = usluga.Opis,
        Cena = usluga.Cena,
        Aktivna = usluga.Aktivna
    };

    public static GostDto ToDto(Gost gost) => new()
    {
        IdGost = gost.IdGost,
        Ime = gost.Ime,
        Prezime = gost.Prezime,
        BrojIsprave = gost.BrojIsprave,
        BrojTelefona = gost.BrojTelefona
    };
    public static PlacanjeDto ToDto(Placanje placanje) => new()
    {
        IdPlacanje = placanje.IdPlacanje,
        Status = placanje.Status,
        NacinPlacanja = placanje.NacinPlacanja,
        Iznos = placanje.Iznos,
        DatumPlacanja = placanje.DatumPlacanja,
        RezervacijaId = placanje.RezervacijaId
    };

    public static StavkaRezervacijeDto ToDto(StavkaRezervacije stavka) => new()
    {
        Id = stavka.Id,
        Rb = stavka.Rb,
        DatumOd = stavka.DatumOd,
        DatumDo = stavka.DatumDo,
        Iznos = stavka.Iznos,
        SobaId = stavka.SobaId,
        SobaOpis = stavka.Soba?.Opis,
        GostIds = stavka.Gosti.Select(x => x.IdGost).ToList(),
        UslugaIds = stavka.Usluge.Select(x => x.IdUsluga).ToList()
    };

    public static RezervacijaDto ToDto(Rezervacija rezervacija) => new()
    {
        IdRezervacija = rezervacija.IdRezervacija,
        Iznos = rezervacija.Iznos,
        DatumKreiranja = rezervacija.DatumKreiranja,
        UserId = rezervacija.UserId,
        Username = rezervacija.User?.Username,
        StavkeRezervacije = rezervacija.StavkeRezervacije.Select(ToDto).ToList(),
        Placanja = rezervacija.Placanja.Select(ToDto).ToList()
    };

    public static ProizvodDTO ToDto(Proizvod p) => new()
    {
        Id = p.Id,
        Naziv = p.Naziv,
        Cena = p.Cena
    };
}
