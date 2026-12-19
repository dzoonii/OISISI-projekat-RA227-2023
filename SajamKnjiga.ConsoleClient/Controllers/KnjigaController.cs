using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class KnjigaController : EntityController
{
    private readonly SajamService _s;

    public KnjigaController(SajamService servis) => _s = servis;

    protected override string Naslov => "KNJIGE";

    protected override void Prikazi()
    {
        var lista = _s.GetKnjige();
        if (lista.Count == 0) { Console.WriteLine("Nema knjiga."); return; }
        Console.WriteLine("ID | ISBN | Naziv | Zanr | Godina | Cena | Strana | IzdavacID | AutoriID | Kupci | Na listi zelja");
        foreach (var k in lista)
            Console.WriteLine($"{k.Id} | {k.Isbn} | {k.Naziv} | {k.Zanr} | {k.GodinaIzdanja} | {k.Cena} | {k.BrojStrana} | {k.IzdavacId} | {string.Join(",", k.AutoriIds)} | {string.Join("; ", k.Kupci.Select(p => p.Ime + " " + p.Prezime))} | {string.Join("; ", k.ZeljeliPosetioci.Select(p => p.Ime + " " + p.Prezime))}");
    }

    private bool IzdavacPostoji(int id) => _s.GetIzdavac(id) != null;
    private bool AutorPostoji(int id) => _s.GetAutor(id) != null;

    protected override void Dodaj()
    {
        var k = _s.DodajKnjigu(new Knjiga
        {
            Isbn = Unos.Tekst("ISBN"),
            Naziv = Unos.Tekst("Naziv"),
            Zanr = Unos.Tekst("Zanr"),
            GodinaIzdanja = Unos.Ceo("Godina izdanja", null, 1000, 2100),
            Cena = Unos.Decimalni("Cena"),
            BrojStrana = Unos.Ceo("Broj strana", null, 1, 10000),
            IzdavacId = Unos.PostojeciId("ID izdavaca", IzdavacPostoji),
            AutoriIds = Unos.ListaIdeva("ID-evi autora", AutorPostoji)
        });
        Console.WriteLine($"Knjiga dodata (ID {k.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID knjige za izmenu", null, 1);
        var k = _s.GetKnjiga(id);
        if (k == null) { Console.WriteLine("Knjiga ne postoji."); return; }

        _s.IzmeniKnjigu(new Knjiga
        {
            Id = id,
            Isbn = Unos.Tekst("ISBN", k.Isbn),
            Naziv = Unos.Tekst("Naziv", k.Naziv),
            Zanr = Unos.Tekst("Zanr", k.Zanr),
            GodinaIzdanja = Unos.Ceo("Godina izdanja", k.GodinaIzdanja, 1000, 2100),
            Cena = Unos.Decimalni("Cena", k.Cena),
            BrojStrana = Unos.Ceo("Broj strana", k.BrojStrana, 1, 10000),
            IzdavacId = Unos.PostojeciId("ID izdavaca", IzdavacPostoji, k.IzdavacId),
            AutoriIds = Unos.ListaIdeva("ID-evi autora", AutorPostoji, k.AutoriIds)
        });
        Console.WriteLine("Knjiga izmenjena.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID knjige za brisanje", null, 1);
        _s.ObrisiKnjigu(id);
        Console.WriteLine("Knjiga obrisana.");
    }
}
