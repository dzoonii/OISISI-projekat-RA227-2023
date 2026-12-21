using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views;

// Glavni prozor (View). Ne sadrzi poslovnu logiku: samo prikazuje podatke
// i reaguje na dogadjaje, a posao prepusta kontrolerima.
public partial class MainWindow : Window
{
    private readonly SajamService _servis;
    private readonly PosetilacController _posetioci;
    private readonly AutorController _autori;
    private readonly KnjigaController _knjige;
    private readonly IzdavacController _izdavaci;
    private readonly DispatcherTimer _sat = new DispatcherTimer();
    private bool _spreman;

    public MainWindow(SajamService servis)
    {
        InitializeComponent();

        _servis = servis;
        _posetioci = new PosetilacController(servis);
        _autori = new AutorController(servis);
        _knjige = new KnjigaController(servis);
        _izdavaci = new IzdavacController(servis);

        // Prozor zauzima 3/4 sirine i visine ekrana i centriran je (WindowStartupLocation="CenterScreen").
        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        // Status bar: trenutni datum i vreme se osvezavaju svake sekunde.
        _sat.Interval = TimeSpan.FromSeconds(1);
        _sat.Tick += (s, e) => OsveziVreme();
        _sat.Start();
        OsveziVreme();

        Tabovi.SelectedIndex = 0;
        _spreman = true;
        OsveziTabove();
    }

    // ===== Status bar =====
    private void OsveziVreme()
    {
        TxtDatum.Text = DateTime.Now.ToString("dd.MM.yyyy");
        TxtVreme.Text = DateTime.Now.ToString("HH:mm:ss");
    }

    // ===== Tabele =====
    // Pretraga vazi samo za aktivni tab, ostali tabovi prikazuju sve entitete.
    private void OsveziTabove()
    {
        if (!_spreman) return;

        string upit = TxtPretraga.Text;
        int aktivni = Tabovi.SelectedIndex;

        GridPosetioci.ItemsSource = _posetioci.Prikazi(aktivni == 0 ? upit : "");
        GridAutori.ItemsSource = _autori.Prikazi(aktivni == 1 ? upit : "");
        GridKnjige.ItemsSource = _knjige.Prikazi(aktivni == 2 ? upit : "");

        TxtTab.Text = (Tabovi.SelectedItem as TabItem)?.Header?.ToString() ?? "";
    }

    private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // SelectionChanged iz tabela (DataGrid) putuje navise do TabControl-a, pa ga ovde filtriramo.
        if (!ReferenceEquals(e.Source, Tabovi)) return;
        if (!_spreman) return;

        TxtPretraga.Text = "";
        OsveziTabove();
    }

    private void Greska(string poruka)
    {
        MessageBox.Show(this, poruka, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void Obavestenje(string poruka)
    {
        MessageBox.Show(this, poruka, "Obaveštenje", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private bool Potvrda(string poruka)
    {
        return MessageBox.Show(this, poruka, "Potvrda brisanja", MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    // ===== Dodavanje (8.10) =====
    private void Novi_Click(object sender, RoutedEventArgs e)
    {
        switch (Tabovi.SelectedIndex)
        {
            case 0: NoviPosetilac(); break;
            case 1: NoviAutor(); break;
            case 2: NovaKnjiga(); break;
        }
    }

    private void NoviPosetilac()
    {
        var dijalog = new PosetilacDialog(null, null, null) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _posetioci.Dodaj(dijalog.Rezultat, dijalog.AdresaRezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    private void NoviAutor()
    {
        var dijalog = new AutorDialog(null, null, null) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _autori.Dodaj(dijalog.Rezultat, dijalog.AdresaRezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    private void NovaKnjiga()
    {
        var izdavaci = _knjige.Izdavaci();
        var autori = _knjige.Autori();
        if (izdavaci.Count == 0 || autori.Count == 0)
        {
            Obavestenje("Da bi se dodala knjiga, u sistemu moraju postojati bar jedan autor i bar jedan izdavač.");
            return;
        }

        var dijalog = new KnjigaDialog(null, izdavaci, autori) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _knjige.Dodaj(dijalog.Rezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    // ===== Izmena (8.11) =====
    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        switch (Tabovi.SelectedIndex)
        {
            case 0: IzmeniPosetioca(); break;
            case 1: IzmeniAutora(); break;
            case 2: IzmeniKnjigu(); break;
        }
    }

    private void Grid_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        // dvoklik na red otvara izmenu, ali samo ako je kliknut stvarni red (ne zaglavlje)
        if (sender is DataGrid grid && grid.SelectedItem != null &&
            e.OriginalSource is DependencyObject izvor && ImaRed(izvor))
            Izmeni_Click(sender, e);
    }

    private static bool ImaRed(DependencyObject element)
    {
        DependencyObject? trenutni = element;
        while (trenutni != null)
        {
            if (trenutni is DataGridRow) return true;
            trenutni = trenutni is System.Windows.Media.Visual
                ? System.Windows.Media.VisualTreeHelper.GetParent(trenutni)
                : LogicalTreeHelper.GetParent(trenutni);
        }
        return false;
    }

    private void IzmeniPosetioca()
    {
        if (GridPosetioci.SelectedItem is not PosetilacRed red)
        {
            Obavestenje("Označite posetioca u tabeli.");
            return;
        }

        var posetilac = _posetioci.Get(red.Id);
        var adresa = posetilac == null ? null : _posetioci.GetAdresa(posetilac.AdresaId);
        if (posetilac == null || adresa == null) return;

        var dijalog = new PosetilacDialog(posetilac, adresa, _posetioci.Detalji(posetilac)) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _posetioci.Izmeni(dijalog.Rezultat, dijalog.AdresaRezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    private void IzmeniAutora()
    {
        if (GridAutori.SelectedItem is not AutorRed red)
        {
            Obavestenje("Označite autora u tabeli.");
            return;
        }

        var autor = _autori.Get(red.Id);
        var adresa = autor == null ? null : _autori.GetAdresa(autor.AdresaId);
        if (autor == null || adresa == null) return;

        var dijalog = new AutorDialog(autor, adresa, _autori.KnjigeAutora(autor)) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _autori.Izmeni(dijalog.Rezultat, dijalog.AdresaRezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    private void IzmeniKnjigu()
    {
        if (GridKnjige.SelectedItem is not KnjigaRed red)
        {
            Obavestenje("Označite knjigu u tabeli.");
            return;
        }

        var knjiga = _knjige.Get(red.Id);
        if (knjiga == null) return;

        var dijalog = new KnjigaDialog(knjiga, _knjige.Izdavaci(), _knjige.Autori()) { Owner = this };
        if (dijalog.ShowDialog() != true) return;

        try { _knjige.Izmeni(dijalog.Rezultat); }
        catch (PoslovnaGreskaException ex) { Greska(ex.Message); }
        OsveziTabove();
    }

    // ===== Brisanje =====
    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            switch (Tabovi.SelectedIndex)
            {
                case 0:
                    if (GridPosetioci.SelectedItem is not PosetilacRed p) { Obavestenje("Označite posetioca u tabeli."); return; }
                    if (Potvrda($"Da li ste sigurni da želite da obrišete posetioca {p.Ime} {p.Prezime}?"))
                        _posetioci.Obrisi(p.Id);
                    break;
                case 1:
                    if (GridAutori.SelectedItem is not AutorRed a) { Obavestenje("Označite autora u tabeli."); return; }
                    if (Potvrda($"Da li ste sigurni da želite da obrišete autora {a.Ime} {a.Prezime}?"))
                        _autori.Obrisi(a.Id);
                    break;
                case 2:
                    if (GridKnjige.SelectedItem is not KnjigaRed k) { Obavestenje("Označite knjigu u tabeli."); return; }
                    if (Potvrda($"Da li ste sigurni da želite da obrišete knjigu '{k.Naziv}'?"))
                        _knjige.Obrisi(k.Id);
                    break;
            }
        }
        catch (PoslovnaGreskaException ex)
        {
            Greska(ex.Message);   // npr. autor koji ima knjige ne moze da se obrise
        }
        OsveziTabove();
    }

    // ===== Pretraga =====
    private void Pretrazi_Click(object sender, RoutedEventArgs e) => OsveziTabove();

    private void TxtPretraga_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) OsveziTabove();
    }

    // ===== Meni =====
    private void Sacuvaj_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _servis.SacuvajSve();
            Obavestenje("Stanje aplikacije je sačuvano.");
        }
        catch (IOException ex)
        {
            Greska("Čuvanje nije uspelo: " + ex.Message);
        }
    }

    private void OtvoriPosetioci_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedIndex = 0;

    private void OtvoriKnjige_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedIndex = 2;

    private void OtvoriAutore_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedIndex = 1;

    private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
    {
        new IzdavaciWindow(_izdavaci) { Owner = this }.ShowDialog();
    }

    private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();

    private void About_Click(object sender, RoutedEventArgs e)
    {
        new AboutWindow { Owner = this }.ShowDialog();
    }

    // Stanje se cuva pri zatvaranju aplikacije.
    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        try
        {
            _servis.SacuvajSve();
        }
        catch (IOException)
        {
            // ako upis ne uspe, aplikacija se ipak zatvara; podaci su sacuvani posle svake izmene
        }
    }
}
