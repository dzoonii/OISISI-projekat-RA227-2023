namespace SajamKnjiga.Core.Utils;

// Greska koja se baca kad je prekrseno poslovno pravilo
// (npr. brisanje autora koji ima knjige). Klijenti je prikazuju korisniku.
public class PoslovnaGreskaException : Exception
{
    public PoslovnaGreskaException(string poruka) : base(poruka)
    {
    }
}
