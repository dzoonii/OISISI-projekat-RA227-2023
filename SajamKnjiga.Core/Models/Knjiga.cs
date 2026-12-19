using System.Text.Json.Serialization;

namespace SajamKnjiga.Core.Models;

public class Knjiga : Entitet
{
    public string Isbn { get; set; } = "";
    public string Naziv { get; set; } = "";
    public string Zanr { get; set; } = "";
    public int GodinaIzdanja { get; set; }
    public decimal Cena { get; set; }
    public int BrojStrana { get; set; }
    public int IzdavacId { get; set; }
    public List<int> AutoriIds { get; set; } = new();   // cuva se u fajlu

    // Liste objekata: NE cuvaju se u fajlu, popunjava ih SajamService.Osvezi()
    [JsonIgnore] public List<Posetilac> Kupci { get; set; } = new();              // kupili knjigu
    [JsonIgnore] public List<Posetilac> ZeljeliPosetioci { get; set; } = new();   // imaju je na listi zelja
}
