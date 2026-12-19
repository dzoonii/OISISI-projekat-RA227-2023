namespace SajamKnjiga.ConsoleClient.Controllers;

// Zajednicka osnova: svaki kontroler ima podmeni sa Prikaz / Dodavanje / Izmena / Brisanje.
public abstract class EntityController
{
    protected abstract string Naslov { get; }
    protected abstract void Prikazi();
    protected abstract void Dodaj();
    protected abstract void Izmeni();
    protected abstract void Obrisi();

    public void Pokreni()
    {
        while (true)
        {
            Console.WriteLine($"\n--- {Naslov} ---");
            Console.WriteLine("1 - Prikaz");
            Console.WriteLine("2 - Dodavanje");
            Console.WriteLine("3 - Izmena");
            Console.WriteLine("4 - Brisanje");
            Console.WriteLine("0 - Nazad");
            Console.Write("Izbor: ");
            string izbor = Console.ReadLine() ?? "";
            if (izbor == "0") return;

            try
            {
                switch (izbor)
                {
                    case "1": Prikazi(); break;
                    case "2": Dodaj(); break;
                    case "3": Izmeni(); break;
                    case "4": Obrisi(); break;
                    default: Console.WriteLine("Nepoznata opcija."); break;
                }
            }
            catch (SajamKnjiga.Core.Utils.PoslovnaGreskaException ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
            }
        }
    }
}
