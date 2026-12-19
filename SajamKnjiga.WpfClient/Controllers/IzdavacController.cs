using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.WpfClient.Controllers;

public class IzdavacController
{
    private readonly SajamService _s;

    public IzdavacController(SajamService servis) => _s = servis;

    public List<IzdavacRed> Prikazi()
    {
        var redovi = new List<IzdavacRed>();
        foreach (var i in _s.GetIzdavaci())
        {
            var sef = _s.GetAutor(i.SefId);
            redovi.Add(new IzdavacRed(i.Id, i.Sifra, i.Naziv, sef == null ? "?" : sef.Ime + " " + sef.Prezime));
        }
        return redovi;
    }

    public Izdavac? Get(int id) => _s.GetIzdavac(id);

    // Za sefa mogu da budu izabrani samo autori sa najmanje 5 godina iskustva.
    public List<Stavka> MogucSefovi()
    {
        return _s.GetAutori()
            .Where(a => _s.MozeBitiSef(a.Id))
            .Select(a => new Stavka(a.Id, a.Ime + " " + a.Prezime))
            .ToList();
    }

    public void Dodaj(Izdavac i) => _s.DodajIzdavaca(i);

    public void Izmeni(Izdavac i) => _s.IzmeniIzdavaca(i);

    public void Obrisi(int id) => _s.ObrisiIzdavaca(id);
}
