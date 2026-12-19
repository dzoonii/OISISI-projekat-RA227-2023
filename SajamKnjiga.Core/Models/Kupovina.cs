namespace SajamKnjiga.Core.Models;

public class Kupovina : Entitet
{
    public int PosetilacId { get; set; }
    public int KnjigaId { get; set; }
    public DateTime DatumKupovine { get; set; }
    public int Ocena { get; set; }          // 1-5
    public string Komentar { get; set; } = "";
}
