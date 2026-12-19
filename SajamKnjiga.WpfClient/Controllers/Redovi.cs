namespace SajamKnjiga.WpfClient.Controllers;

// Redovi tabela: samo ono sto se prikazuje korisniku.

public record PosetilacRed(int Id, string BrojKartice, string Ime, string Prezime, string Adresa, string Status);

public record AutorRed(int Id, string Ime, string Prezime, string BrojLicneKarte, DateTime DatumRodjenja, string Email);

public record KnjigaRed(int Id, string Isbn, string Naziv, decimal Cena, int GodinaIzdanja, string Zanr);

public record IzdavacRed(int Id, string Sifra, string Naziv, string Sef);

public record KupljenaRed(string Isbn, string Naziv, DateTime Datum, int Ocena, decimal Cena);

public record ZeljaRed(string Isbn, string Naziv, decimal Cena);

public record KnjigaAutoraRed(string Isbn, string Naziv, int GodinaIzdanja, string Zanr);

// Stavka za padajuce liste (ComboBox): Id i tekst koji se prikazuje.
public record Stavka(int Id, string Tekst);

public record PosetilacDetalji(List<KupljenaRed> Kupljene, List<ZeljaRed> Zelje, double ProsecnaOcena, decimal Ukupno);
