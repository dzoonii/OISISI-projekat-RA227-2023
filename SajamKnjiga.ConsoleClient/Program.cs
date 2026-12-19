using SajamKnjiga.ConsoleClient.Controllers;
using SajamKnjiga.Core.Services;

// Servis se pravi jednom; ucitava podatke iz fajlova pri pokretanju.
var servis = new SajamService();

var posetioci = new PosetilacController(servis);
var autori = new AutorController(servis);
var knjige = new KnjigaController(servis);
var kupovine = new KupovinaController(servis);
var izdavaci = new IzdavacController(servis);
var adrese = new AdresaController(servis);

// Glavni meni: bira se entitet, pa se otvara podmeni sa 4 funkcionalnosti (8.1 - 8.4).
while (true)
{
    Console.WriteLine("\n===== SAJAM KNJIGA =====");
    Console.WriteLine("1 - Posetioci");
    Console.WriteLine("2 - Autori");
    Console.WriteLine("3 - Knjige");
    Console.WriteLine("4 - Kupovine");
    Console.WriteLine("5 - Izdavaci");
    Console.WriteLine("6 - Adrese");
    Console.WriteLine("0 - Izlaz");
    Console.Write("Izbor: ");

    switch (Console.ReadLine())
    {
        case "1": posetioci.Pokreni(); break;
        case "2": autori.Pokreni(); break;
        case "3": knjige.Pokreni(); break;
        case "4": kupovine.Pokreni(); break;
        case "5": izdavaci.Pokreni(); break;
        case "6": adrese.Pokreni(); break;
        case "0":
            servis.SacuvajSve();   // podaci su vec sacuvani posle svake izmene, ovo je dodatna sigurnost
            return;
        default: Console.WriteLine("Nepoznata opcija."); break;
    }
}
