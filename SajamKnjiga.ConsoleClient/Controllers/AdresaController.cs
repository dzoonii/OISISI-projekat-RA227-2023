using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class AdresaController : EntityController
{
    private readonly SajamService _s;

    public AdresaController(SajamService servis) => _s = servis;

    protected override string Naslov => "ADRESE";

    protected override void Prikazi()
    {
        var lista = _s.GetAdrese();
        if (lista.Count == 0) { Console.WriteLine("Nema adresa."); return; }
        Console.WriteLine("ID | Ulica | Broj | Grad | Drzava");
        foreach (var a in lista)
            Console.WriteLine($"{a.Id} | {a.Ulica} | {a.Broj} | {a.Grad} | {a.Drzava}");
    }

    protected override void Dodaj()
    {
        var a = _s.DodajAdresu(new Adresa
        {
            Ulica = Unos.Tekst("Ulica"),
            Broj = Unos.Tekst("Broj"),
            Grad = Unos.Tekst("Grad"),
            Drzava = Unos.Tekst("Drzava")
        });
        Console.WriteLine($"Adresa dodata (ID {a.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID adrese za izmenu", null, 1);
        var stara = _s.GetAdresa(id);
        if (stara == null) { Console.WriteLine("Adresa ne postoji."); return; }

        _s.IzmeniAdresu(new Adresa
        {
            Id = id,
            Ulica = Unos.Tekst("Ulica", stara.Ulica),
            Broj = Unos.Tekst("Broj", stara.Broj),
            Grad = Unos.Tekst("Grad", stara.Grad),
            Drzava = Unos.Tekst("Drzava", stara.Drzava)
        });
        Console.WriteLine("Adresa izmenjena.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID adrese za brisanje", null, 1);
        _s.ObrisiAdresu(id);
        Console.WriteLine("Adresa obrisana.");
    }
}
