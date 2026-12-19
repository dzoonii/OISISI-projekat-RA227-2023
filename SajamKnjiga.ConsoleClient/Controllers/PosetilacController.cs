using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class PosetilacController : EntityController
{
    private readonly SajamService _s;

    public PosetilacController(SajamService servis) => _s = servis;

    protected override string Naslov => "POSETIOCI";

    protected override void Prikazi()
    {
        var lista = _s.GetPosetioci();
        if (lista.Count == 0) { Console.WriteLine("Nema posetilaca."); return; }
        Console.WriteLine("ID | Ime | Prezime | Rodjen | Adresa | Telefon | Email | Clanska karta | God. clanstva | Status | Prosek | Kupovina | Lista zelja");
        foreach (var p in lista)
            Console.WriteLine($"{p.Id} | {p.Ime} | {p.Prezime} | {p.DatumRodjenja:dd.MM.yyyy} | {_s.AdresaTekst(p.AdresaId)} | {p.Telefon} | {p.Email} | {p.BrojClanskeKarte} | {p.GodinaClanstva} | {p.Status} | {p.ProsecnaOcena:F2} | {p.Kupovine.Count} | {string.Join("; ", p.ListaZelja.Select(k => k.Naziv))}");
    }

    private bool AdresaPostoji(int id) => _s.GetAdresa(id) != null;

    protected override void Dodaj()
    {
        var p = _s.DodajPosetioca(new Posetilac
        {
            Ime = Unos.Tekst("Ime"),
            Prezime = Unos.Tekst("Prezime"),
            DatumRodjenja = Unos.Datum("Datum rodjenja"),
            AdresaId = Unos.PostojeciId("ID adrese", AdresaPostoji),
            Telefon = Unos.Tekst("Telefon"),
            Email = Unos.Tekst("Email"),
            BrojClanskeKarte = Unos.Tekst("Broj clanske karte (npr. CK-1-2023)"),
            GodinaClanstva = Unos.Ceo("Tekuca godina clanstva", null, 1, 100),
            Status = Unos.Status()
        });
        Console.WriteLine($"Posetilac dodat (ID {p.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID posetioca za izmenu", null, 1);
        var p = _s.GetPosetilac(id);
        if (p == null) { Console.WriteLine("Posetilac ne postoji."); return; }

        _s.IzmeniPosetioca(new Posetilac
        {
            Id = id,
            Ime = Unos.Tekst("Ime", p.Ime),
            Prezime = Unos.Tekst("Prezime", p.Prezime),
            DatumRodjenja = Unos.Datum("Datum rodjenja", p.DatumRodjenja),
            AdresaId = Unos.PostojeciId("ID adrese", AdresaPostoji, p.AdresaId),
            Telefon = Unos.Tekst("Telefon", p.Telefon),
            Email = Unos.Tekst("Email", p.Email),
            BrojClanskeKarte = Unos.Tekst("Broj clanske karte", p.BrojClanskeKarte),
            GodinaClanstva = Unos.Ceo("Tekuca godina clanstva", p.GodinaClanstva, 1, 100),
            Status = Unos.Status(p.Status)
        });
        Console.WriteLine("Posetilac izmenjen.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID posetioca za brisanje", null, 1);
        _s.ObrisiPosetioca(id);
        Console.WriteLine("Posetilac obrisan.");
    }
}
