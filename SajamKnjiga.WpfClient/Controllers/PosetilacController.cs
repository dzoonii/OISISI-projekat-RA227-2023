using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.WpfClient.Controllers;

public class PosetilacController
{
    private readonly SajamService _s;

    public PosetilacController(SajamService servis) => _s = servis;

    public List<PosetilacRed> Prikazi(string upit)
    {
        return Pretraga.Posetioci(_s.GetPosetioci(), upit)
            .Select(p => new PosetilacRed(p.Id, p.BrojClanskeKarte, p.Ime, p.Prezime,
                _s.AdresaTekst(p.AdresaId), p.Status == StatusPosetioca.V ? "VIP" : "Redovan"))
            .ToList();
    }

    public Posetilac? Get(int id) => _s.GetPosetilac(id);

    public Adresa? GetAdresa(int id) => _s.GetAdresa(id);

    public PosetilacDetalji Detalji(Posetilac p)
    {
        var kupljene = new List<KupljenaRed>();
        foreach (var k in p.Kupovine)
        {
            var knjiga = _s.GetKnjiga(k.KnjigaId);
            if (knjiga != null)
                kupljene.Add(new KupljenaRed(knjiga.Isbn, knjiga.Naziv, k.DatumKupovine, k.Ocena, knjiga.Cena));
        }
        var zelje = p.ListaZelja.Select(k => new ZeljaRed(k.Isbn, k.Naziv, k.Cena)).ToList();
        return new PosetilacDetalji(kupljene, zelje, p.ProsecnaOcena, kupljene.Sum(k => k.Cena));
    }

    // Posetilac i adresa se unose zajedno (veza 1-1).
    public void Dodaj(Posetilac p, Adresa a)
    {
        var dodata = _s.DodajAdresu(a);
        try
        {
            p.AdresaId = dodata.Id;
            _s.DodajPosetioca(p);
        }
        catch
        {
            _s.ObrisiAdresu(dodata.Id);   // ne ostavljamo adresu bez posetioca
            throw;
        }
    }

    public void Izmeni(Posetilac p, Adresa a)
    {
        var stari = _s.GetPosetilac(p.Id) ?? throw new PoslovnaGreskaException("Posetilac ne postoji.");
        p.AdresaId = stari.AdresaId;
        a.Id = stari.AdresaId;
        _s.IzmeniAdresu(a);
        _s.IzmeniPosetioca(p);
    }

    public void Obrisi(int id)
    {
        var p = _s.GetPosetilac(id) ?? throw new PoslovnaGreskaException("Posetilac ne postoji.");
        int adresaId = p.AdresaId;
        _s.ObrisiPosetioca(id);
        if (!_s.AdresaSeKoristi(adresaId)) _s.ObrisiAdresu(adresaId);
    }
}
