using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Utils;

// Tekstualna pretraga (bez razlike izmedju velikih i malih slova).
// Upit se sastoji od reci razdvojenih zarezima.
public static class Pretraga
{
    private static List<string> Reci(string upit)
    {
        return upit.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    private static bool Sadrzi(string tekst, string deo)
    {
        return tekst.Contains(deo, StringComparison.CurrentCultureIgnoreCase);
    }

    // 1 rec: prezime; 2 reci: prezime, ime; 3 reci: broj clanske karte, ime, prezime
    public static List<Posetilac> Posetioci(IEnumerable<Posetilac> lista, string upit)
    {
        var reci = Reci(upit);
        if (reci.Count == 0) return lista.ToList();
        if (reci.Count > 3) return new List<Posetilac>();

        return lista.Where(p => reci.Count switch
        {
            1 => Sadrzi(p.Prezime, reci[0]),
            2 => Sadrzi(p.Prezime, reci[0]) && Sadrzi(p.Ime, reci[1]),
            _ => Sadrzi(p.BrojClanskeKarte, reci[0]) && Sadrzi(p.Ime, reci[1]) && Sadrzi(p.Prezime, reci[2])
        }).ToList();
    }

    // 1 rec: prezime; 2 reci: prezime, ime
    public static List<Autor> Autori(IEnumerable<Autor> lista, string upit)
    {
        var reci = Reci(upit);
        if (reci.Count == 0) return lista.ToList();
        if (reci.Count > 2) return new List<Autor>();

        return lista.Where(a => reci.Count == 1
            ? Sadrzi(a.Prezime, reci[0])
            : Sadrzi(a.Prezime, reci[0]) && Sadrzi(a.Ime, reci[1])).ToList();
    }

    // deo naziva ili deo ISBN broja
    public static List<Knjiga> Knjige(IEnumerable<Knjiga> lista, string upit)
    {
        string trazeno = upit.Trim();
        if (trazeno == "") return lista.ToList();
        return lista.Where(k => Sadrzi(k.Naziv, trazeno) || Sadrzi(k.Isbn, trazeno)).ToList();
    }
}
