using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.WpfClient.Controllers;

public class KnjigaController
{
    private readonly SajamService _s;

    public KnjigaController(SajamService servis) => _s = servis;

    public List<KnjigaRed> Prikazi(string upit)
    {
        return Pretraga.Knjige(_s.GetKnjige(), upit)
            .Select(k => new KnjigaRed(k.Id, k.Isbn, k.Naziv, k.Cena, k.GodinaIzdanja, k.Zanr))
            .ToList();
    }

    public Knjiga? Get(int id) => _s.GetKnjiga(id);

    // Liste za padajuce menije u dijalogu
    public List<Stavka> Izdavaci()
    {
        return _s.GetIzdavaci().Select(i => new Stavka(i.Id, i.Naziv)).ToList();
    }

    public List<Stavka> Autori()
    {
        return _s.GetAutori().Select(a => new Stavka(a.Id, a.Ime + " " + a.Prezime)).ToList();
    }

    public void Dodaj(Knjiga k)
    {
        _s.DodajKnjigu(k);
    }

    // Dijalog bira jednog (glavnog) autora. Ostali autori knjige (ako ih ima) ostaju sacuvani.
    public void Izmeni(Knjiga k)
    {
        var stara = _s.GetKnjiga(k.Id) ?? throw new PoslovnaGreskaException("Knjiga ne postoji.");
        int glavni = k.AutoriIds[0];
        var ostali = stara.AutoriIds.Skip(1).Where(id => id != glavni);
        k.AutoriIds = new List<int> { glavni }.Concat(ostali).ToList();
        _s.IzmeniKnjigu(k);
    }

    public void Obrisi(int id)
    {
        _s.ObrisiKnjigu(id);
    }
}
