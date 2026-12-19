using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class IzdavacController : EntityController
{
    private readonly SajamService _s;

    public IzdavacController(SajamService servis) => _s = servis;

    protected override string Naslov => "IZDAVACI";

    protected override void Prikazi()
    {
        var lista = _s.GetIzdavaci();
        if (lista.Count == 0) { Console.WriteLine("Nema izdavaca."); return; }
        Console.WriteLine("ID | Sifra | Naziv | Sef (autor) | Autori | Knjige");
        foreach (var i in lista)
        {
            var sef = _s.GetAutor(i.SefId);
            string imeSefa = sef == null ? "?" : $"{sef.Ime} {sef.Prezime}";
            Console.WriteLine($"{i.Id} | {i.Sifra} | {i.Naziv} | {i.SefId} ({imeSefa}) | {string.Join("; ", i.Autori.Select(a => a.Ime + " " + a.Prezime))} | {string.Join("; ", i.Knjige.Select(k => k.Naziv))}");
        }
    }

    private int UnesiSefa(int? staro = null)
    {
        while (true)
        {
            int id = Unos.PostojeciId("ID sefa (autor sa min. 5 god. iskustva)", x => _s.GetAutor(x) != null, staro);
            if (_s.MozeBitiSef(id)) return id;
            Console.WriteLine("Taj autor ima manje od 5 godina iskustva.");
        }
    }

    protected override void Dodaj()
    {
        var i = _s.DodajIzdavaca(new Izdavac
        {
            Sifra = Unos.Tekst("Sifra"),
            Naziv = Unos.Tekst("Naziv"),
            SefId = UnesiSefa()
        });
        Console.WriteLine($"Izdavac dodat (ID {i.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID izdavaca za izmenu", null, 1);
        var i = _s.GetIzdavac(id);
        if (i == null) { Console.WriteLine("Izdavac ne postoji."); return; }

        _s.IzmeniIzdavaca(new Izdavac
        {
            Id = id,
            Sifra = Unos.Tekst("Sifra", i.Sifra),
            Naziv = Unos.Tekst("Naziv", i.Naziv),
            SefId = UnesiSefa(i.SefId)
        });
        Console.WriteLine("Izdavac izmenjen.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID izdavaca za brisanje", null, 1);
        _s.ObrisiIzdavaca(id);
        Console.WriteLine("Izdavac obrisan.");
    }
}
