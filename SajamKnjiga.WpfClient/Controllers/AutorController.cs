using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.WpfClient.Controllers;

public class AutorController
{
    private readonly SajamService _s;

    public AutorController(SajamService servis) => _s = servis;

    public List<AutorRed> Prikazi(string upit)
    {
        return Pretraga.Autori(_s.GetAutori(), upit)
            .Select(a => new AutorRed(a.Id, a.Ime, a.Prezime, a.BrojLicneKarte, a.DatumRodjenja, a.Email))
            .ToList();
    }

    public Autor? Get(int id) => _s.GetAutor(id);

    public Adresa? GetAdresa(int id) => _s.GetAdresa(id);

    public List<KnjigaAutoraRed> KnjigeAutora(Autor a)
    {
        return a.Knjige.Select(k => new KnjigaAutoraRed(k.Isbn, k.Naziv, k.GodinaIzdanja, k.Zanr)).ToList();
    }

    // Autor i adresa se unose zajedno (veza 1-1).
    public void Dodaj(Autor a, Adresa adresa)
    {
        var dodata = _s.DodajAdresu(adresa);
        try
        {
            a.AdresaId = dodata.Id;
            _s.DodajAutora(a);
        }
        catch
        {
            _s.ObrisiAdresu(dodata.Id);
            throw;
        }
    }

    public void Izmeni(Autor a, Adresa adresa)
    {
        var stari = _s.GetAutor(a.Id) ?? throw new PoslovnaGreskaException("Autor ne postoji.");
        a.AdresaId = stari.AdresaId;
        adresa.Id = stari.AdresaId;
        _s.IzmeniAdresu(adresa);
        _s.IzmeniAutora(a);
    }

    public void Obrisi(int id)
    {
        var a = _s.GetAutor(id) ?? throw new PoslovnaGreskaException("Autor ne postoji.");
        int adresaId = a.AdresaId;
        _s.ObrisiAutora(id);
        if (!_s.AdresaSeKoristi(adresaId)) _s.ObrisiAdresu(adresaId);
    }
}
