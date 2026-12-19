using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class AutorController : EntityController
{
    private readonly SajamService _s;

    public AutorController(SajamService servis) => _s = servis;

    protected override string Naslov => "AUTORI";

    protected override void Prikazi()
    {
        var lista = _s.GetAutori();
        if (lista.Count == 0) { Console.WriteLine("Nema autora."); return; }
        Console.WriteLine("ID | Ime | Prezime | Rodjen | Adresa | Telefon | Email | LK | God. iskustva | Knjige");
        foreach (var a in lista)
            Console.WriteLine($"{a.Id} | {a.Ime} | {a.Prezime} | {a.DatumRodjenja:dd.MM.yyyy} | {_s.AdresaTekst(a.AdresaId)} | {a.Telefon} | {a.Email} | {a.BrojLicneKarte} | {a.GodineIskustva} | {string.Join("; ", a.Knjige.Select(k => k.Naziv))}");
    }

    private bool AdresaPostoji(int id) => _s.GetAdresa(id) != null;

    protected override void Dodaj()
    {
        var a = _s.DodajAutora(new Autor
        {
            Ime = Unos.Tekst("Ime"),
            Prezime = Unos.Tekst("Prezime"),
            DatumRodjenja = Unos.Datum("Datum rodjenja"),
            AdresaId = Unos.PostojeciId("ID adrese", AdresaPostoji),
            Telefon = Unos.Tekst("Telefon"),
            Email = Unos.Tekst("Email"),
            BrojLicneKarte = Unos.Tekst("Broj licne karte"),
            GodineIskustva = Unos.Ceo("Godine iskustva", null, 0, 80)
        });
        Console.WriteLine($"Autor dodat (ID {a.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID autora za izmenu", null, 1);
        var a = _s.GetAutor(id);
        if (a == null) { Console.WriteLine("Autor ne postoji."); return; }

        _s.IzmeniAutora(new Autor
        {
            Id = id,
            Ime = Unos.Tekst("Ime", a.Ime),
            Prezime = Unos.Tekst("Prezime", a.Prezime),
            DatumRodjenja = Unos.Datum("Datum rodjenja", a.DatumRodjenja),
            AdresaId = Unos.PostojeciId("ID adrese", AdresaPostoji, a.AdresaId),
            Telefon = Unos.Tekst("Telefon", a.Telefon),
            Email = Unos.Tekst("Email", a.Email),
            BrojLicneKarte = Unos.Tekst("Broj licne karte", a.BrojLicneKarte),
            GodineIskustva = Unos.Ceo("Godine iskustva", a.GodineIskustva, 0, 80)
        });
        Console.WriteLine("Autor izmenjen.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID autora za brisanje", null, 1);
        _s.ObrisiAutora(id);
        Console.WriteLine("Autor obrisan.");
    }
}
