using Microsoft.EntityFrameworkCore;
using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Infrastructure;

public static class DataInitializer
{
    public static void Initialize(VillaSorrentoContext context)
    {
        context.Database.Migrate();

        if (context.Users.Any())
        {
            return;
        }

        var admin1 = new User { Username = "admin", Password = "admin", Uloga = "admin", BrojIsprave = "111", BrojTelefona = "0601111111" };
        var admin2 = new User { Username = "admin2", Password = "admin2", Uloga = "admin", BrojIsprave = "222", BrojTelefona = "060222222" };
        var klijent1 = new User { Username = "klijent1", Password = "klijent1", Uloga = "klijent", BrojIsprave = "333", BrojTelefona = "0603333333" };

        var jednokrevetnaBp = new TipSobe { Naziv = "jednokrevetna bp", Opis = "Jednokrevetna soba bez pogleda na more", Kapacitet = 1 };
        var dvokrevetnaBp = new TipSobe { Naziv = "dvokrevetna bp", Opis = "Dvokrevetna soba bez pogleda na more", Kapacitet = 2 };
        var dvokrevetnaPm = new TipSobe { Naziv = "dvokrevetna pm", Opis = "Dvokrevetna soba sa pogledom na more", Kapacitet = 2 };
        var trokrevetnaPm = new TipSobe { Naziv = "trokrevetna pm", Opis = "Trokrevetna soba sa pogledom na more", Kapacitet = 3 };
        var dvokrevetnaDeluxe = new TipSobe { Naziv = "dvokrevetna deluxe", Opis = "Deluxe dvokrevetna soba", Kapacitet = 2 };

        var proizvod1 = new Proizvod { Naziv = "Proizvod1", Cena = 100.00 };
        var proizvod2 = new Proizvod { Naziv = "Proizvod2", Cena = 200.00 };


        context.Users.AddRange(admin1, admin2, klijent1);
        context.TipoviSoba.AddRange(jednokrevetnaBp, dvokrevetnaBp, dvokrevetnaPm, trokrevetnaPm, dvokrevetnaDeluxe);
        context.Proizvodi.AddRange(proizvod1, proizvod2);
        context.Sobe.AddRange(
            new Soba { Opis = "Dvokrevetna sa pogledom na more", Cena = 120.00, JedinicaMere = "noc", Dostupna = true, TipSobe = dvokrevetnaPm, SlikaUrl = "dvokrevetna_pm.jpg" },
            new Soba { Opis = "Jednokrevetna bez pogleda na more", Cena = 80.00, JedinicaMere = "noc", Dostupna = true, TipSobe = jednokrevetnaBp, SlikaUrl = "jednokrevetna_bp.jpg" },
            new Soba { Opis = "Dvokrevetna bez pogleda na more", Cena = 100.00, JedinicaMere = "noc", Dostupna = true, TipSobe = dvokrevetnaBp, SlikaUrl = "dvokrevetna_bp.jpeg" },
            new Soba { Opis = "Trokrevetna sa pogledom na more", Cena = 150.00, JedinicaMere = "noc", Dostupna = true, TipSobe = trokrevetnaPm, SlikaUrl = "trokrevetna_pm.jpg" },
            new Soba { Opis = "Dvokrevetna soba sa pogledom na more", Cena = 90.00, JedinicaMere = "noc", Dostupna = false, TipSobe = dvokrevetnaPm, SlikaUrl = "dvokrevetna_pm2.jpg" },
            new Soba { Opis = "Dvokrevetna deluxe", Cena = 200.00, JedinicaMere = "noc", Dostupna = true, TipSobe = dvokrevetnaDeluxe, SlikaUrl = "dvokrevetna_deluxe.jpg" });
        context.Usluge.AddRange(
            new Usluga { Naziv = "Dorucak", Opis = "Dorucak za jednog gosta", Cena = 12.00, Aktivna = true },
            new Usluga { Naziv = "Parking", Opis = "Parking mesto za jedan dan", Cena = 8.00, Aktivna = true },
            new Usluga { Naziv = "Spa paket", Opis = "Koriscenje spa centra", Cena = 30.00, Aktivna = true });

        context.SaveChanges();
    }
}
