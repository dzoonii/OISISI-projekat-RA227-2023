using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.Core.Services;

// Poslovna logika: ovde su sva pravila (provere, zavisnosti pri brisanju).
// Konzola i WPF samo pozivaju ove metode, a pravila se ne ponavljaju u klijentima.
public class SajamService
{
    public const int MinGodinaIskustvaZaSefa = 5;

    private readonly JsonDao<Adresa> _adrese = new("adrese.json");
    private readonly JsonDao<Autor> _autori = new("autori.json");
    private readonly JsonDao<Izdavac> _izdavaci = new("izdavaci.json");
    private readonly JsonDao<Knjiga> _knjige = new("knjige.json");
    private readonly JsonDao<Posetilac> _posetioci = new("posetioci.json");
    private readonly JsonDao<Kupovina> _kupovine = new("kupovine.json");

    public SajamService()
    {
        Osvezi();
    }

    // Cuva stanje svih entiteta u fajlove (DAO ionako cuva posle svake izmene).
    public void SacuvajSve()
    {
        _adrese.Sacuvaj();
        _autori.Sacuvaj();
        _izdavaci.Sacuvaj();
        _knjige.Sacuvaj();
        _posetioci.Sacuvaj();
        _kupovine.Sacuvaj();
    }

    // Popunjava liste u modelima (Kupovine, Knjige, Kupci...) iz ID-eva.
    // Poziva se pri pokretanju i posle svake izmene podataka.
    private void Osvezi()
    {
        foreach (var p in _posetioci.GetAll())
        {
            p.Kupovine = _kupovine.GetAll().Where(k => k.PosetilacId == p.Id).ToList();
            p.ListaZelja = _knjige.GetAll().Where(k => p.ListaZeljaKnjigaIds.Contains(k.Id)).ToList();
        }

        foreach (var a in _autori.GetAll())
            a.Knjige = _knjige.GetAll().Where(k => k.AutoriIds.Contains(a.Id)).ToList();

        foreach (var k in _knjige.GetAll())
        {
            k.Kupci = _kupovine.GetAll()
                .Where(x => x.KnjigaId == k.Id)
                .Select(x => _posetioci.GetById(x.PosetilacId))
                .OfType<Posetilac>()
                .Distinct()
                .ToList();
            k.ZeljeliPosetioci = _posetioci.GetAll().Where(p => p.ListaZeljaKnjigaIds.Contains(k.Id)).ToList();
        }

        foreach (var i in _izdavaci.GetAll())
        {
            i.Knjige = _knjige.GetAll().Where(k => k.IzdavacId == i.Id).ToList();
            i.Autori = i.Knjige
                .SelectMany(k => k.AutoriIds)
                .Distinct()
                .Select(id => _autori.GetById(id))
                .OfType<Autor>()
                .ToList();
        }
    }

    private static void Obavezno(string vrednost, string naziv)
    {
        if (string.IsNullOrWhiteSpace(vrednost))
            throw new PoslovnaGreskaException($"Polje '{naziv}' ne sme biti prazno.");
    }

    // ================= ADRESE =================
    public List<Adresa> GetAdrese() => _adrese.GetAll();

    public Adresa? GetAdresa(int id) => _adrese.GetById(id);

    // Citljiv tekst adrese za prikaz (umesto golog ID-a).
    public string AdresaTekst(int adresaId)
    {
        var a = _adrese.GetById(adresaId);
        return a == null ? "?" : a.ToString();
    }

    private static void ProveriAdresu(Adresa a)
    {
        Obavezno(a.Ulica, "Ulica");
        Obavezno(a.Broj, "Broj");
        Obavezno(a.Grad, "Grad");
        Obavezno(a.Drzava, "Drzava");
    }

    public Adresa DodajAdresu(Adresa a)
    {
        ProveriAdresu(a);
        _adrese.Add(a);
        Osvezi();
        return a;
    }

    public void IzmeniAdresu(Adresa izmenjena)
    {
        ProveriAdresu(izmenjena);
        if (_adrese.GetById(izmenjena.Id) == null) throw new PoslovnaGreskaException("Adresa ne postoji.");
        _adrese.Update(izmenjena);
        Osvezi();
    }

    public bool AdresaSeKoristi(int adresaId)
    {
        return _posetioci.GetAll().Any(p => p.AdresaId == adresaId) ||
               _autori.GetAll().Any(a => a.AdresaId == adresaId);
    }

    public void ObrisiAdresu(int id)
    {
        if (AdresaSeKoristi(id))
            throw new PoslovnaGreskaException("Adresa se koristi (posetilac ili autor), ne moze se obrisati.");
        if (!_adrese.Delete(id)) throw new PoslovnaGreskaException("Adresa ne postoji.");
        Osvezi();
    }

    // ================= AUTORI =================
    public List<Autor> GetAutori() => _autori.GetAll();

    public Autor? GetAutor(int id) => _autori.GetById(id);

    private void ProveriAutora(Autor a)
    {
        Obavezno(a.Ime, "Ime");
        Obavezno(a.Prezime, "Prezime");
        Obavezno(a.Telefon, "Telefon");
        Obavezno(a.Email, "Email");
        Obavezno(a.BrojLicneKarte, "Broj licne karte");
        if (a.DatumRodjenja > DateTime.Today) throw new PoslovnaGreskaException("Datum rodjenja ne moze biti u buducnosti.");
        if (a.GodineIskustva < 0) throw new PoslovnaGreskaException("Godine iskustva ne mogu biti negativne.");
        if (_adrese.GetById(a.AdresaId) == null) throw new PoslovnaGreskaException("Adresa ne postoji.");
    }

    public Autor DodajAutora(Autor a)
    {
        ProveriAutora(a);
        _autori.Add(a);
        Osvezi();
        return a;
    }

    // izmenjen je "odvojen" objekat sa istim Id-em; prepisuju se samo osnovni podaci
    public void IzmeniAutora(Autor izmenjen)
    {
        var stari = _autori.GetById(izmenjen.Id) ?? throw new PoslovnaGreskaException("Autor ne postoji.");
        ProveriAutora(izmenjen);

        // ako je autor sef izdavaca, mora i dalje imati dovoljno iskustva
        if (izmenjen.GodineIskustva < MinGodinaIskustvaZaSefa &&
            _izdavaci.GetAll().Any(i => i.SefId == izmenjen.Id))
            throw new PoslovnaGreskaException("Autor je sef izdavaca, mora imati najmanje " + MinGodinaIskustvaZaSefa + " godina iskustva.");

        stari.Ime = izmenjen.Ime;
        stari.Prezime = izmenjen.Prezime;
        stari.DatumRodjenja = izmenjen.DatumRodjenja;
        stari.AdresaId = izmenjen.AdresaId;
        stari.Telefon = izmenjen.Telefon;
        stari.Email = izmenjen.Email;
        stari.BrojLicneKarte = izmenjen.BrojLicneKarte;
        stari.GodineIskustva = izmenjen.GodineIskustva;
        _autori.Update(stari);
        Osvezi();
    }

    public void ObrisiAutora(int id)
    {
        if (_knjige.GetAll().Any(k => k.AutoriIds.Contains(id)))
            throw new PoslovnaGreskaException("Autor ima knjige, ne moze se obrisati.");
        if (_izdavaci.GetAll().Any(i => i.SefId == id))
            throw new PoslovnaGreskaException("Autor je sef izdavaca, ne moze se obrisati.");
        if (!_autori.Delete(id)) throw new PoslovnaGreskaException("Autor ne postoji.");
        Osvezi();
    }

    // ================= IZDAVACI =================
    public List<Izdavac> GetIzdavaci() => _izdavaci.GetAll();

    public Izdavac? GetIzdavac(int id) => _izdavaci.GetById(id);

    // Sef mora biti postojeci autor sa najmanje 5 godina iskustva.
    public bool MozeBitiSef(int autorId)
    {
        var autor = _autori.GetById(autorId);
        return autor != null && autor.GodineIskustva >= MinGodinaIskustvaZaSefa;
    }

    private void ProveriIzdavaca(Izdavac i)
    {
        Obavezno(i.Sifra, "Sifra");
        Obavezno(i.Naziv, "Naziv");
        if (_autori.GetById(i.SefId) == null) throw new PoslovnaGreskaException("Sef mora biti postojeci autor.");
        if (!MozeBitiSef(i.SefId))
            throw new PoslovnaGreskaException("Sef mora imati najmanje " + MinGodinaIskustvaZaSefa + " godina iskustva.");
    }

    public Izdavac DodajIzdavaca(Izdavac i)
    {
        ProveriIzdavaca(i);
        _izdavaci.Add(i);
        Osvezi();
        return i;
    }

    public void IzmeniIzdavaca(Izdavac izmenjen)
    {
        var stari = _izdavaci.GetById(izmenjen.Id) ?? throw new PoslovnaGreskaException("Izdavac ne postoji.");
        ProveriIzdavaca(izmenjen);
        stari.Sifra = izmenjen.Sifra;
        stari.Naziv = izmenjen.Naziv;
        stari.SefId = izmenjen.SefId;
        _izdavaci.Update(stari);
        Osvezi();
    }

    public void ObrisiIzdavaca(int id)
    {
        if (_knjige.GetAll().Any(k => k.IzdavacId == id))
            throw new PoslovnaGreskaException("Izdavac ima knjige, ne moze se obrisati.");
        if (!_izdavaci.Delete(id)) throw new PoslovnaGreskaException("Izdavac ne postoji.");
        Osvezi();
    }

    // ================= KNJIGE =================
    public List<Knjiga> GetKnjige() => _knjige.GetAll();

    public Knjiga? GetKnjiga(int id) => _knjige.GetById(id);

    private void ProveriKnjigu(Knjiga k)
    {
        Obavezno(k.Isbn, "ISBN");
        Obavezno(k.Naziv, "Naziv");
        Obavezno(k.Zanr, "Zanr");
        if (k.GodinaIzdanja < 1000 || k.GodinaIzdanja > DateTime.Today.Year + 1)
            throw new PoslovnaGreskaException("Godina izdanja nije ispravna.");
        if (k.Cena < 0) throw new PoslovnaGreskaException("Cena ne moze biti negativna.");
        if (k.BrojStrana <= 0) throw new PoslovnaGreskaException("Broj strana mora biti veci od 0.");
        if (_izdavaci.GetById(k.IzdavacId) == null) throw new PoslovnaGreskaException("Izdavac ne postoji.");
        if (k.AutoriIds.Count == 0) throw new PoslovnaGreskaException("Knjiga mora imati bar jednog autora.");
        foreach (int autorId in k.AutoriIds)
            if (_autori.GetById(autorId) == null) throw new PoslovnaGreskaException($"Autor sa ID {autorId} ne postoji.");
    }

    public Knjiga DodajKnjigu(Knjiga k)
    {
        ProveriKnjigu(k);
        _knjige.Add(k);
        Osvezi();
        return k;
    }

    public void IzmeniKnjigu(Knjiga izmenjena)
    {
        var stara = _knjige.GetById(izmenjena.Id) ?? throw new PoslovnaGreskaException("Knjiga ne postoji.");
        ProveriKnjigu(izmenjena);
        stara.Isbn = izmenjena.Isbn;
        stara.Naziv = izmenjena.Naziv;
        stara.Zanr = izmenjena.Zanr;
        stara.GodinaIzdanja = izmenjena.GodinaIzdanja;
        stara.Cena = izmenjena.Cena;
        stara.BrojStrana = izmenjena.BrojStrana;
        stara.IzdavacId = izmenjena.IzdavacId;
        stara.AutoriIds = new List<int>(izmenjena.AutoriIds);
        _knjige.Update(stara);
        Osvezi();
    }

    public void ObrisiKnjigu(int id)
    {
        if (_kupovine.GetAll().Any(x => x.KnjigaId == id))
            throw new PoslovnaGreskaException("Knjiga je kupljena, ne moze se obrisati.");
        if (_posetioci.GetAll().Any(p => p.ListaZeljaKnjigaIds.Contains(id)))
            throw new PoslovnaGreskaException("Knjiga je na listi zelja nekog posetioca, ne moze se obrisati.");
        if (!_knjige.Delete(id)) throw new PoslovnaGreskaException("Knjiga ne postoji.");
        Osvezi();
    }

    // ================= POSETIOCI =================
    public List<Posetilac> GetPosetioci() => _posetioci.GetAll();

    public Posetilac? GetPosetilac(int id) => _posetioci.GetById(id);

    private void ProveriPosetioca(Posetilac p)
    {
        Obavezno(p.Ime, "Ime");
        Obavezno(p.Prezime, "Prezime");
        Obavezno(p.Telefon, "Telefon");
        Obavezno(p.Email, "Email");
        Obavezno(p.BrojClanskeKarte, "Broj clanske karte");
        if (p.DatumRodjenja > DateTime.Today) throw new PoslovnaGreskaException("Datum rodjenja ne moze biti u buducnosti.");
        if (p.GodinaClanstva < 1) throw new PoslovnaGreskaException("Godina clanstva mora biti veca od 0.");
        if (_adrese.GetById(p.AdresaId) == null) throw new PoslovnaGreskaException("Adresa ne postoji.");
    }

    public Posetilac DodajPosetioca(Posetilac p)
    {
        ProveriPosetioca(p);
        _posetioci.Add(p);
        Osvezi();
        return p;
    }

    // izmenjen je "odvojen" objekat sa istim Id-em; prepisuju se samo osnovni podaci
    public void IzmeniPosetioca(Posetilac izmenjen)
    {
        var stari = _posetioci.GetById(izmenjen.Id) ?? throw new PoslovnaGreskaException("Posetilac ne postoji.");
        ProveriPosetioca(izmenjen);
        stari.Ime = izmenjen.Ime;
        stari.Prezime = izmenjen.Prezime;
        stari.DatumRodjenja = izmenjen.DatumRodjenja;
        stari.AdresaId = izmenjen.AdresaId;
        stari.Telefon = izmenjen.Telefon;
        stari.Email = izmenjen.Email;
        stari.BrojClanskeKarte = izmenjen.BrojClanskeKarte;
        stari.GodinaClanstva = izmenjen.GodinaClanstva;
        stari.Status = izmenjen.Status;
        _posetioci.Update(stari);
        Osvezi();
    }

    public void ObrisiPosetioca(int id)
    {
        if (_kupovine.GetAll().Any(k => k.PosetilacId == id))
            throw new PoslovnaGreskaException("Posetilac ima kupovine, ne moze se obrisati.");
        if (!_posetioci.Delete(id)) throw new PoslovnaGreskaException("Posetilac ne postoji.");
        Osvezi();
    }

    // ================= KUPOVINE =================
    public List<Kupovina> GetKupovine() => _kupovine.GetAll();

    public Kupovina? GetKupovina(int id) => _kupovine.GetById(id);

    private void ProveriKupovinu(Kupovina k)
    {
        if (_posetioci.GetById(k.PosetilacId) == null) throw new PoslovnaGreskaException("Posetilac ne postoji.");
        if (_knjige.GetById(k.KnjigaId) == null) throw new PoslovnaGreskaException("Knjiga ne postoji.");
        if (k.Ocena < 1 || k.Ocena > 5) throw new PoslovnaGreskaException("Ocena mora biti od 1 do 5.");
        if (k.DatumKupovine > DateTime.Today) throw new PoslovnaGreskaException("Datum kupovine ne moze biti u buducnosti.");
        Obavezno(k.Komentar, "Komentar");
    }

    public Kupovina DodajKupovinu(Kupovina k)
    {
        ProveriKupovinu(k);
        _kupovine.Add(k);
        Osvezi();
        return k;
    }

    public void IzmeniKupovinu(Kupovina izmenjena)
    {
        var stara = _kupovine.GetById(izmenjena.Id) ?? throw new PoslovnaGreskaException("Kupovina ne postoji.");
        ProveriKupovinu(izmenjena);
        stara.PosetilacId = izmenjena.PosetilacId;
        stara.KnjigaId = izmenjena.KnjigaId;
        stara.DatumKupovine = izmenjena.DatumKupovine;
        stara.Ocena = izmenjena.Ocena;
        stara.Komentar = izmenjena.Komentar;
        _kupovine.Update(stara);
        Osvezi();
    }

    public void ObrisiKupovinu(int id)
    {
        if (!_kupovine.Delete(id)) throw new PoslovnaGreskaException("Kupovina ne postoji.");
        Osvezi();
    }
}
