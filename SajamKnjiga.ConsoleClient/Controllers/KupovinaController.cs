using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class KupovinaController : EntityController
{
    private readonly SajamService _s;

    public KupovinaController(SajamService servis) => _s = servis;

    protected override string Naslov => "KUPOVINE";

    protected override void Prikazi()
    {
        var lista = _s.GetKupovine();
        if (lista.Count == 0) { Console.WriteLine("Nema kupovina."); return; }
        Console.WriteLine("ID | PosetilacID | KnjigaID | Datum | Ocena | Komentar");
        foreach (var k in lista)
            Console.WriteLine($"{k.Id} | {k.PosetilacId} | {k.KnjigaId} | {k.DatumKupovine:dd.MM.yyyy} | {k.Ocena} | {k.Komentar}");
    }

    private bool PosetilacPostoji(int id) => _s.GetPosetilac(id) != null;
    private bool KnjigaPostoji(int id) => _s.GetKnjiga(id) != null;

    protected override void Dodaj()
    {
        var k = _s.DodajKupovinu(new Kupovina
        {
            PosetilacId = Unos.PostojeciId("ID posetioca", PosetilacPostoji),
            KnjigaId = Unos.PostojeciId("ID knjige", KnjigaPostoji),
            DatumKupovine = Unos.Datum("Datum kupovine"),
            Ocena = Unos.Ceo("Ocena (1-5)", null, 1, 5),
            Komentar = Unos.Tekst("Komentar")
        });
        Console.WriteLine($"Kupovina dodata (ID {k.Id}).");
    }

    protected override void Izmeni()
    {
        int id = Unos.Ceo("ID kupovine za izmenu", null, 1);
        var k = _s.GetKupovina(id);
        if (k == null) { Console.WriteLine("Kupovina ne postoji."); return; }

        _s.IzmeniKupovinu(new Kupovina
        {
            Id = id,
            PosetilacId = Unos.PostojeciId("ID posetioca", PosetilacPostoji, k.PosetilacId),
            KnjigaId = Unos.PostojeciId("ID knjige", KnjigaPostoji, k.KnjigaId),
            DatumKupovine = Unos.Datum("Datum kupovine", k.DatumKupovine),
            Ocena = Unos.Ceo("Ocena (1-5)", k.Ocena, 1, 5),
            Komentar = Unos.Tekst("Komentar", k.Komentar)
        });
        Console.WriteLine("Kupovina izmenjena.");
    }

    protected override void Obrisi()
    {
        int id = Unos.Ceo("ID kupovine za brisanje", null, 1);
        _s.ObrisiKupovinu(id);
        Console.WriteLine("Kupovina obrisana.");
    }
}
