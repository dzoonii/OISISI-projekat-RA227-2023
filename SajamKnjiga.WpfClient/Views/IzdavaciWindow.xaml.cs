using System.Windows;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Prozor za upravljanje izdavacima (File -> Open -> Izdavaci).
public partial class IzdavaciWindow : Window
{
    private readonly IzdavacController _kontroler;

    public IzdavaciWindow(IzdavacController kontroler)
    {
        InitializeComponent();
        _kontroler = kontroler;
        Osvezi();
    }

    private void Osvezi()
    {
        GridIzdavaci.ItemsSource = _kontroler.Prikazi();
    }

    private void Greska(string poruka)
    {
        MessageBox.Show(this, poruka, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void Dodaj_Click(object sender, RoutedEventArgs e)
    {
        var sefovi = _kontroler.MogucSefovi();
        if (sefovi.Count == 0)
        {
            Greska("Ne postoji nijedan autor sa najmanje 5 godina iskustva. Prvo dodajte takvog autora.");
            return;
        }

        var dijalog = new IzdavacDialog(null, sefovi) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _kontroler.Dodaj(dijalog.Rezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        Osvezi();
    }

    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        if (GridIzdavaci.SelectedItem is not IzdavacRed red)
        {
            MessageBox.Show(this, "Označite izdavača u tabeli.", "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var izdavac = _kontroler.Get(red.Id);
        if (izdavac == null) return;

        var dijalog = new IzdavacDialog(izdavac, _kontroler.MogucSefovi()) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _kontroler.Izmeni(dijalog.Rezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        Osvezi();
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        if (GridIzdavaci.SelectedItem is not IzdavacRed red)
        {
            MessageBox.Show(this, "Označite izdavača u tabeli.", "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var odgovor = MessageBox.Show(this, $"Da li ste sigurni da želite da obrišete izdavača '{red.Naziv}'?",
            "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (odgovor != MessageBoxResult.Yes) return;

        try { _kontroler.Obrisi(red.Id); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        Osvezi();
    }
}
