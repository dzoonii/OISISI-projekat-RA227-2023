using System.Text.Json.Serialization;

namespace SajamKnjiga.Core.Models;

public class Posetilac : Entitet
{
    public string Ime { get; set; } = "";
    public string Prezime { get; set; } = "";
    public DateTime DatumRodjenja { get; set; }
    public int AdresaId { get; set; }
    public string Telefon { get; set; } = "";
    public string Email { get; set; } = "";
    public string BrojClanskeKarte { get; set; } = "";   // npr. CK-1-2023
    public int GodinaClanstva { get; set; }
    public StatusPosetioca Status { get; set; }
    public List<int> ListaZeljaKnjigaIds { get; set; } = new();   // cuva se u fajlu

    // Liste objekata: NE cuvaju se u fajlu, popunjava ih SajamService.Osvezi()
    [JsonIgnore] public List<Kupovina> Kupovine { get; set; } = new();
    [JsonIgnore] public List<Knjiga> ListaZelja { get; set; } = new();

    // Racuna se iz kupovina, ne cuva se
    [JsonIgnore]
    public double ProsecnaOcena => Kupovine.Count == 0 ? 0 : Kupovine.Average(k => k.Ocena);
}
